using Microsoft.EntityFrameworkCore;
using APIStarterX.Models;

namespace APIStarterX.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<APIStarterX.Models.DeveloperModel> DeveloperModel { get; set; } = default!;
        public DbSet<APIStarterX.Models.TrainingModel> TrainingModel { get; set; } = default!;
        public DbSet<APIStarterX.Models.AuditLogModel> AuditLogs { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure owned types
            modelBuilder.Entity<AuditLogModel>().OwnsOne(a => a.RequestInfo);
            modelBuilder.Entity<AuditLogModel>().OwnsOne(a => a.ResponseInfo);
        }
    }
}
