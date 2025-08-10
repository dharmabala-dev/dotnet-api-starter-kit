using ApiStarterX.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiStarterX.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // existing DbSets you had (e.g. AuditLog) - keep them
   
        public DbSet<Event> Events { get; set; } = null!;
    }
}
