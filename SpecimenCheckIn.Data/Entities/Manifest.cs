using System;
using System.Collections.Generic;

namespace SpecimenCheckIn.Data.Entities
{
    public class Manifest
    {
        public int Id { get; set; }

        public int LabId { get; set; }

        public string Code { get; set; }

        public ManifestStatus Status { get; set; }

        public DateTime SentAt { get; set; }

        public string? Clinic { get; set; }

        public string? Bay { get; set; }

        public string? Sender { get; set; }

        public Lab Lab { get; set; }

        public ICollection<Specimen> Specimens { get; set; }
    }
}
