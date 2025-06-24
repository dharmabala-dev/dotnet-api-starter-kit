using Microsoft.EntityFrameworkCore;
using ApiStarterX.Models;

namespace ApiStarterX.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Developer> Developers { get; set; }
        public DbSet<TrainingAssignment> TrainingAssignments { get; set; }
    }
}


