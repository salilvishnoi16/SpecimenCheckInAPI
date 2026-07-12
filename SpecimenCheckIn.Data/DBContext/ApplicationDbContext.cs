using Microsoft.EntityFrameworkCore;
using SpecimenCheckIn.Data.Entities;

namespace SpecimenCheckIn.Data.DBContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Lab> Labs { get; set; }

        public DbSet<Manifest> Manifests { get; set; }

        public DbSet<Specimen> Specimens { get; set; }

        public DbSet<Discrepancy> Discrepancies { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<Lab>().HasData(
        //        new Lab { Id = 1, Name = "Lab A" },
        //        new Lab { Id = 2, Name = "Lab B" });
        //}
    }
}
