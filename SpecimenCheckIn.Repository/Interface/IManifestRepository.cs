using SpecimenCheckIn.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SpecimenCheckIn.Repository.Interface
{
    public interface IManifestRepository
    {
        Task<List<Manifest>> GetManifestListAsync(int labId);

        Task<Manifest> GetManifestAsync(int manifestId, int labId);

        Task<bool> CloseManifestAsync(int manifestId, int labId);
    }
}
