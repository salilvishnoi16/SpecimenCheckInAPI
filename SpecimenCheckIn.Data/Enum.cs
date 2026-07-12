
namespace SpecimenCheckIn.Data
{
    public enum ManifestStatus
    {
        Open = 1,
        Closed = 2,
        ClosedWithDiscrepancy = 3
    }

    public enum SpecimenStatus
    {
        Pending = 1,
        Received = 2,
        Flagged = 3
    }

    public enum DiscrepancyType
    {
        Missing = 1,
        OffManifest = 2
    }

    public enum DiscrepancyStatus
    {
        Open = 1,
        Resolved = 2
    }
}
