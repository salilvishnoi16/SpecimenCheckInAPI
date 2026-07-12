using Microsoft.EntityFrameworkCore;
using SpecimenCheckIn.Data;
using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;

namespace SpecimenCheckIn.Business
{
    public class ManifestService : IManifestService
    {
        private readonly ApplicationDbContext _context;

        public ManifestService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Manifest>>
            GetManifests(int labId)
        {
            return await _context.Manifests
                .Where(x => x.LabId == labId)
                .ToListAsync();
        }

        public async Task<Manifest>
            GetManifest(
                int manifestId,
                int labId)
        {
            return await _context.Manifests
                .Include(x => x.Specimens)
                .FirstOrDefaultAsync(x =>
                    x.Id == manifestId &&
                    x.LabId == labId);
        }

        public async Task ReceiveSpecimen(
            int manifestId,
            int specimenId,
            int labId)
        {
            var specimen = await _context.Specimens
                .Include(x => x.Manifest)
                .FirstOrDefaultAsync(x =>
                    x.Id == specimenId &&
                    x.ManifestId == manifestId &&
                    x.Manifest.LabId == labId);

            if (specimen == null)
                throw new Exception("Specimen not found");

            if (specimen.Status ==
                SpecimenStatus.Received)
                return;

            specimen.Status =
                SpecimenStatus.Received;

            await _context.SaveChangesAsync();
        }

        public async Task FlagSpecimen(
            int manifestId,
            int specimenId,
            int labId)
        {
            var specimen = await _context.Specimens
                .Include(x => x.Manifest)
                .FirstOrDefaultAsync(x =>
                    x.Id == specimenId &&
                    x.Manifest.LabId == labId);

            specimen.Status =
                SpecimenStatus.Flagged;

            _context.Discrepancies.Add(
                new Discrepancy
                {
                    ManifestId = manifestId,
                    SpecimenId = specimenId,
                    Type = DiscrepancyType.Missing,
                    Status = DiscrepancyStatus.Open
                });

            await _context.SaveChangesAsync();
        }

        public async Task CloseManifest(
            int manifestId,
            int labId)
        {
            var manifest = await GetManifest(
                manifestId,
                labId);

            bool pendingExists =
                manifest.Specimens.Any(x =>
                    x.Status ==
                    SpecimenStatus.Pending);

            if (pendingExists)
                throw new Exception(
                    "Manifest cannot be closed");

            manifest.Status =
                ManifestStatus.Closed;

            await _context.SaveChangesAsync();
        }
    }
}
