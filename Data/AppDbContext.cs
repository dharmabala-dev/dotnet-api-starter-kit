using Microsoft.EntityFrameworkCore;
using ApiStarterX.Models;

namespace ApiStarterX.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EventModel> Events { get; set; }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<AuditLogModel> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Registration → Event relationship
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Event)
                .WithMany()
                .HasForeignKey(r => r.EventId);
        }
    }
}
