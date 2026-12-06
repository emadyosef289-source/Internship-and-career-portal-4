using Microsoft.EntityFrameworkCore;
using InternshipCareerPortal.Models;

namespace InternshipCareerPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Recruiter> Recruiters { get; set; }

        public DbSet<Administrator> Administrators { get; set; }

        public DbSet<CompanyProfile> CompanyProfiles { get; set; }

        public DbSet<CV> CVs { get; set; }

        public DbSet<InternshipListing> InternshipListings { get; set; }

        public DbSet<Application> Applications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<InternshipListing>()
                .HasOne(i => i.CompanyProfile)
                .WithMany()
                .HasForeignKey(i => i.CompanyId);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.InternshipListing)
                .WithMany()
                .HasForeignKey(a => a.ListingId);

            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.StudentId, a.ListingId })
                .IsUnique();

            modelBuilder.Entity<Application>()
                .HasOne(a => a.CV)
                .WithMany()
                .HasForeignKey(a => a.CVId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}