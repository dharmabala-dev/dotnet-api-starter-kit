using Microsoft.EntityFrameworkCore;

namespace APIStarterX.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {

    }
}
