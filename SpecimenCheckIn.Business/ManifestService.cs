using Microsoft.EntityFrameworkCore;
using SpecimenCheckIn.Business.DTOs;
using SpecimenCheckIn.Business.Exceptions;
using SpecimenCheckIn.Data;
using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;

namespace SpecimenCheckIn.Business
{
    public class ManifestService : IManifestService
    {
        private readonly ApplicationDbContext _context;

        public ManifestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ManifestListItemDto>> GetManifests(int labId)
        {
            var manifests = await _context.Manifests
                .AsNoTracking()
                .Where(x => x.LabId == labId)
                .Include(x => x.Specimens)
                .OrderByDescending(x => x.SentAt)
                .ToListAsync();

            return manifests.Select(m => new ManifestListItemDto(
                m.Id,
                m.Code,
                m.Status.ToString(),
                m.SentAt,
                m.Clinic,
                m.Bay,
                m.Specimens.Count,
                m.Specimens.Count(s => s.Status == SpecimenStatus.Received),
                m.Specimens.Count(s => s.Status == SpecimenStatus.Pending),
                m.Specimens.Count(s => s.Status == SpecimenStatus.Flagged)
            )).ToList();
        }

        public async Task<ManifestDetailDto> GetManifest(int manifestId, int labId)
        {
            var manifest = await LoadManifestAsync(manifestId, labId);

            return ToDetail(manifest);
        }

        public async Task<ManifestDetailDto> ReceiveSpecimen(
            int manifestId,
            int specimenId,
            int labId)
        {
            var manifest = await LoadManifestAsync(manifestId, labId);

            if (manifest.Status != ManifestStatus.Open)
            {
                throw new BusinessRuleException(
                    "Cannot modify a manifest that is not Open.");
            }

            var specimen = manifest.Specimens
                .FirstOrDefault(x => x.Id == specimenId);

            if (specimen == null)
            {
                throw new NotFoundException(
                    $"Specimen {specimenId} not found on manifest {manifestId}.");
            }

            // Idempotent: receiving an already-received bottle is a no-op.
            if (specimen.Status == SpecimenStatus.Received)
            {
                return ToDetail(manifest);
            }

            // Moving from Flagged -> Received also resolves the discrepancy.
            if (specimen.Status == SpecimenStatus.Flagged)
            {
                var open = await _context.Discrepancies
                    .Where(d => d.SpecimenId == specimen.Id
                                && d.Status == DiscrepancyStatus.Open)
                    .ToListAsync();

                foreach (var d in open)
                {
                    d.Status = DiscrepancyStatus.Resolved;
                }
            }

            specimen.Status = SpecimenStatus.Received;
            specimen.ReceivedBy ??= "Lab Tech 1";
            specimen.ReceivedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ToDetail(manifest);
        }

        public async Task<ManifestDetailDto> FlagSpecimen(
            int manifestId,
            int specimenId,
            int labId)
        {
            var manifest = await LoadManifestAsync(manifestId, labId);

            if (manifest.Status != ManifestStatus.Open)
            {
                throw new BusinessRuleException(
                    "Cannot modify a manifest that is not Open.");
            }

            var specimen = manifest.Specimens
                .FirstOrDefault(x => x.Id == specimenId);

            if (specimen == null)
            {
                throw new NotFoundException(
                    $"Specimen {specimenId} not found on manifest {manifestId}.");
            }

            if (specimen.Status == SpecimenStatus.Received)
            {
                throw new BusinessRuleException(
                    "Cannot flag a specimen that has already been received.");
            }

            // Idempotent: only raise one open discrepancy per specimen.
            if (specimen.Status != SpecimenStatus.Flagged)
            {
                specimen.Status = SpecimenStatus.Flagged;

                var existing = await _context.Discrepancies
                    .AnyAsync(d => d.SpecimenId == specimen.Id
                                    && d.Status == DiscrepancyStatus.Open);

                if (!existing)
                {
                    _context.Discrepancies.Add(new Discrepancy
                    {
                        ManifestId = manifestId,
                        SpecimenId = specimenId,
                        Type = DiscrepancyType.Missing,
                        Status = DiscrepancyStatus.Open
                    });
                }

                await _context.SaveChangesAsync();
            }

            return ToDetail(manifest);
        }

        public async Task<ManifestDetailDto> CloseManifest(int manifestId, int labId)
        {
            var manifest = await LoadManifestAsync(manifestId, labId);

            if (manifest.Status != ManifestStatus.Open)
            {
                throw new BusinessRuleException(
                    "Manifest is already closed.");
            }

            var pending = manifest.Specimens
                .Any(x => x.Status == SpecimenStatus.Pending);

            if (pending)
            {
                throw new BusinessRuleException(
                    "Manifest cannot be closed while specimens are still Pending.");
            }

            var hasFlagged = manifest.Specimens
                .Any(x => x.Status == SpecimenStatus.Flagged);

            manifest.Status = hasFlagged
                ? ManifestStatus.ClosedWithDiscrepancy
                : ManifestStatus.Closed;

            await _context.SaveChangesAsync();

            return ToDetail(manifest);
        }

        private async Task<Manifest> LoadManifestAsync(int manifestId, int labId)
        {
            var manifest = await _context.Manifests
                .Include(x => x.Specimens)
                .FirstOrDefaultAsync(x =>
                    x.Id == manifestId && x.LabId == labId);

            if (manifest == null)
            {
                throw new NotFoundException(
                    $"Manifest {manifestId} not found.");
            }

            return manifest;
        }

        private static ManifestDetailDto ToDetail(Manifest m)
        {
            var expected = m.Specimens.Count;
            var received = m.Specimens.Count(s => s.Status == SpecimenStatus.Received);
            var pending = m.Specimens.Count(s => s.Status == SpecimenStatus.Pending);
            var flagged = m.Specimens.Count(s => s.Status == SpecimenStatus.Flagged);

            return new ManifestDetailDto(
                m.Id,
                m.Code,
                m.Status.ToString(),
                m.SentAt,
                m.Clinic,
                m.Bay,
                m.Sender,
                expected,
                received,
                pending,
                flagged,
                m.Status == ManifestStatus.Open && pending == 0,
                m.Specimens
                    .OrderBy(s => s.Code)
                    .Select(s => new SpecimenDto(
                        s.Id,
                        s.Code,
                        s.Patient,
                        s.Status.ToString(),
                        s.Site,
                        s.Provider,
                        s.ReceivedBy,
                        s.ReceivedAt)));
        }
    }
}

