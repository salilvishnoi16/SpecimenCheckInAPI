namespace SpecimenCheckIn.Business.DTOs
{
    public record ManifestListItemDto(
        int Id,
        string Code,
        string Status,
        DateTime SentAt,
        string? Clinic,
        string? Bay,
        int Expected,
        int Received,
        int Pending,
        int Flagged);

    public record SpecimenDto(
        int Id,
        string Code,
        string Patient,
        string Status,
        string? Site,
        string? Provider,
        string? ReceivedBy,
        DateTime? ReceivedAt);

    public record ManifestDetailDto(
        int Id,
        string Code,
        string Status,
        DateTime SentAt,
        string? Clinic,
        string? Bay,
        string? Sender,
        int Expected,
        int Received,
        int Pending,
        int Flagged,
        bool CanClose,
        IEnumerable<SpecimenDto> Specimens);
}
