using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SpecimenCheckIn.Business;
using SpecimenCheckIn.Business.Exceptions;
using SpecimenCheckIn.Data;
using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;
using Xunit;

namespace SpecimenCheckIn.Tests
{
    public class ManifestServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ApplicationDbContext _context;
        private readonly ManifestService _service;

        private const int LabA = 1;
        private const int LabB = 2;

        public ManifestServiceTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();

            SeedTwoLabs();

            _service = new ManifestService(_context);
        }

        private void SeedTwoLabs()
        {
            var labA = new Lab { Id = LabA, Name = "Lab A" };
            var labB = new Lab { Id = LabB, Name = "Lab B" };
            _context.Labs.AddRange(labA, labB);

            _context.Manifests.Add(new Manifest
            {
                Id = 10,
                LabId = LabA,
                Code = "MF-A-1",
                Status = ManifestStatus.Open,
                SentAt = DateTime.UtcNow,
                Specimens = new List<Specimen>
                {
                    new() { Id = 100, Code = "SP-A-1", Patient = "P1", Status = SpecimenStatus.Pending },
                    new() { Id = 101, Code = "SP-A-2", Patient = "P2", Status = SpecimenStatus.Pending }
                }
            });

            _context.Manifests.Add(new Manifest
            {
                Id = 20,
                LabId = LabB,
                Code = "MF-B-1",
                Status = ManifestStatus.Open,
                SentAt = DateTime.UtcNow,
                Specimens = new List<Specimen>
                {
                    new() { Id = 200, Code = "SP-B-1", Patient = "P3", Status = SpecimenStatus.Pending }
                }
            });

            _context.SaveChanges();
        }

        // --- Reconciliation ---

        [Fact]
        public async Task Receive_MarksSpecimenReceived()
        {
            var detail = await _service.ReceiveSpecimen(10, 100, LabA);

            Assert.Equal(1, detail.Received);
            Assert.Equal(1, detail.Pending);
        }

        [Fact]
        public async Task Receive_IsIdempotent()
        {
            await _service.ReceiveSpecimen(10, 100, LabA);
            var second = await _service.ReceiveSpecimen(10, 100, LabA);

            Assert.Equal(1, second.Received);
        }

        [Fact]
        public async Task Flag_RaisesDiscrepancyOnce()
        {
            await _service.FlagSpecimen(10, 100, LabA);
            await _service.FlagSpecimen(10, 100, LabA);

            var open = _context.Discrepancies
                .Count(d => d.SpecimenId == 100 && d.Status == DiscrepancyStatus.Open);

            Assert.Equal(1, open);
        }

        [Fact]
        public async Task Close_FailsIfPendingSpecimensRemain()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _service.CloseManifest(10, LabA));
        }

        [Fact]
        public async Task Close_ClosedWithDiscrepancy_WhenAnyFlagged()
        {
            await _service.ReceiveSpecimen(10, 100, LabA);
            await _service.FlagSpecimen(10, 101, LabA);

            var detail = await _service.CloseManifest(10, LabA);

            Assert.Equal(ManifestStatus.ClosedWithDiscrepancy.ToString(), detail.Status);
        }

        [Fact]
        public async Task Close_Closed_WhenAllReceived()
        {
            await _service.ReceiveSpecimen(10, 100, LabA);
            await _service.ReceiveSpecimen(10, 101, LabA);

            var detail = await _service.CloseManifest(10, LabA);

            Assert.Equal(ManifestStatus.Closed.ToString(), detail.Status);
        }

        [Fact]
        public async Task Flag_Then_Receive_ResolvesDiscrepancy()
        {
            await _service.FlagSpecimen(10, 100, LabA);
            await _service.ReceiveSpecimen(10, 100, LabA);

            var open = _context.Discrepancies
                .Count(d => d.SpecimenId == 100 && d.Status == DiscrepancyStatus.Open);

            Assert.Equal(0, open);
        }

        // --- Tenant isolation ---

        [Fact]
        public async Task GetManifests_OnlyReturnsCurrentLab()
        {
            var listA = await _service.GetManifests(LabA);
            var listB = await _service.GetManifests(LabB);

            Assert.All(listA, m => Assert.StartsWith("MF-A", m.Code));
            Assert.All(listB, m => Assert.StartsWith("MF-B", m.Code));
        }

        [Fact]
        public async Task GetManifest_OtherTenant_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.GetManifest(10, LabB));
        }

        [Fact]
        public async Task Receive_OtherTenant_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.ReceiveSpecimen(10, 100, LabB));

            // And Lab A's data must be untouched.
            var stillPending = _context.Specimens
                .Single(s => s.Id == 100).Status;
            Assert.Equal(SpecimenStatus.Pending, stillPending);
        }

        [Fact]
        public async Task Flag_OtherTenant_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.FlagSpecimen(10, 100, LabB));
        }

        [Fact]
        public async Task Close_OtherTenant_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.CloseManifest(10, LabB));
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
