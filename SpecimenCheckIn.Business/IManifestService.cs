using SpecimenCheckIn.Business.DTOs;

namespace SpecimenCheckIn.Business
{
    public interface IManifestService
    {
        Task<List<ManifestListItemDto>> GetManifests(int labId);

        Task<ManifestDetailDto> GetManifest(int manifestId, int labId);

        Task<ManifestDetailDto> ReceiveSpecimen(int manifestId, int specimenId, int labId);

        Task<ManifestDetailDto> FlagSpecimen(int manifestId, int specimenId, int labId);

        Task<ManifestDetailDto> CloseManifest(int manifestId, int labId);
    }
}

