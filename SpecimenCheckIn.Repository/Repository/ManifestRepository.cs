using Microsoft.EntityFrameworkCore;
using SpecimenCheckIn.Data;
using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;
using SpecimenCheckIn.Repository.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SpecimenCheckIn.Repository.Repository
{
    public class ManifestRepository
    : IManifestRepository
    {
        private readonly ApplicationDbContext _context;

        public ManifestRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Manifest>>
            GetManifestListAsync(int labId)
        {
            return await _context.Manifests
                .Where(x => x.LabId == labId)
                .ToListAsync();
        }

        public async Task<Manifest>
            GetManifestAsync(
                int manifestId,
                int labId)
        {
            return await _context.Manifests
                .Include(x => x.Specimens)
                .FirstOrDefaultAsync(x =>
                    x.Id == manifestId &&
                    x.LabId == labId);
        }

        public async Task<bool>
            CloseManifestAsync(
                int manifestId,
                int labId)
        {
            var manifest = await GetManifestAsync(
                manifestId,
                labId);

            if (manifest == null)
                return false;

            manifest.Status =
                ManifestStatus.Closed;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
