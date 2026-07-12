using SpecimenCheckIn.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SpecimenCheckIn.Business
{
    public interface IManifestService
    {
        Task<List<Manifest>> GetManifests(int labId);

        Task<Manifest> GetManifest(int manifestId, int labId);

        Task ReceiveSpecimen(int manifestId, int specimenId, int labId);

        Task FlagSpecimen(int manifestId, int specimenId, int labId);

        Task CloseManifest(int manifestId, int labId);
    }
}
