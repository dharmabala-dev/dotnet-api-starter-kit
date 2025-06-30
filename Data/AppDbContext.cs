using Microsoft.EntityFrameworkCore;
using APIStarterX.Models;

namespace APIStarterX.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<APIStarterX.Models.DeveloperModel> DeveloperModel { get; set; } = default!;
        public DbSet<APIStarterX.Models.TrainingModel> TrainingModel { get; set; } = default!;

    }
}
