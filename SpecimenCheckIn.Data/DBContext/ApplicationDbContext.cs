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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lab>(e =>
            {
                e.Property(x => x.Name).IsRequired().HasMaxLength(120);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Manifest>(e =>
            {
                e.Property(x => x.Code).IsRequired().HasMaxLength(60);
                e.HasIndex(x => new { x.LabId, x.Code }).IsUnique();
                e.HasOne(x => x.Lab)
                    .WithMany(x => x.Manifests)
                    .HasForeignKey(x => x.LabId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Specimen>(e =>
            {
                e.Property(x => x.Code).IsRequired().HasMaxLength(60);
                e.Property(x => x.Patient).HasMaxLength(120);
                e.HasIndex(x => new { x.ManifestId, x.Code }).IsUnique();
                e.HasOne(x => x.Manifest)
                    .WithMany(x => x.Specimens)
                    .HasForeignKey(x => x.ManifestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Discrepancy>(e =>
            {
                e.HasOne(x => x.Manifest)
                    .WithMany()
                    .HasForeignKey(x => x.ManifestId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Specimen)
                    .WithMany()
                    .HasForeignKey(x => x.SpecimenId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
