using System.Collections.Generic;

namespace SpecimenCheckIn.Data.Entities
{
    public class Lab
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Manifest> Manifests { get; set; }
    }
}
