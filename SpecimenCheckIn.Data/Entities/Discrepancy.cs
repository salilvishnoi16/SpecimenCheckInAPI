namespace SpecimenCheckIn.Data.Entities
{
    public class Discrepancy
    {
        public int Id { get; set; }

        public int ManifestId { get; set; }

        public int SpecimenId { get; set; }

        public DiscrepancyType Type { get; set; }

        public DiscrepancyStatus Status { get; set; }

        public Manifest Manifest { get; set; }

        public Specimen Specimen { get; set; }
    }
}
