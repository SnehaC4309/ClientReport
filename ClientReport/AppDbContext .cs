using ClientReport.Models;
using Microsoft.EntityFrameworkCore;



namespace ClientReport
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<UploadReport> UploadReports { get; set; }
        public DbSet<ClientDetails> ClientDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set default string length
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(string))
                    {
                        property.SetMaxLength(500);
                    }
                }
            }

            // Relationship mapping
            modelBuilder.Entity<ClientDetails>()
                .HasOne(c => c.UploadReport)
                .WithMany(r => r.Records)
                .HasForeignKey(c => c.UploadReportId);
        }
    }
}








