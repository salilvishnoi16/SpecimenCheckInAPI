using System;
using System.Text.Json.Serialization;

namespace SpecimenCheckIn.Data.Entities
{
    public class Specimen
    {
        public int Id { get; set; }

        public int ManifestId { get; set; }

        public string Code { get; set; }

        public string Patient { get; set; }

        public SpecimenStatus Status { get; set; }

        public string? Site { get; set; }

        public string? Provider { get; set; }

        public string? ReceivedBy { get; set; }

        public DateTime? ReceivedAt { get; set; }

        [JsonIgnore]
        public Manifest Manifest { get; set; }
    }
}
