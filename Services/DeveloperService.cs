using APIStarterX.Data;
using APIStarterX.Models;
using Microsoft.EntityFrameworkCore;

namespace APIStarterX.Services
{
    public class DeveloperService : IDeveloperService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        public DeveloperService(AppDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        public async Task<DeveloperModel?> CreateDeveloperAsync(DeveloperModel developer)
        {
            developer.Password = _passwordHasher.Hash(developer.Password);
            if (developer.Id == 0)
            {
                var lastDeveloper = await _context.DeveloperModel.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                if (lastDeveloper == null)
                {
                    developer.Id = 1;
                }
                else
                {
                    developer.Id = lastDeveloper.Id + 1;
                }
            }
            else
            {
                if (DeveloperExists(developer.Id))
                {
                    return null;
                }
            }
            _context.DeveloperModel.Add(developer);
            await _context.SaveChangesAsync();
            return developer;
        }

        public async Task<IEnumerable<DeveloperModel>> GetAllDevelopersAsync()
        {
            return await _context.DeveloperModel.ToListAsync();
        }

        public async Task<IEnumerable<DeveloperModel>> GetDevelopersByRoleAsync(string role)
        {
            return await _context.DeveloperModel.Where(d => d.Role.Trim().ToUpper() == role.Trim().ToUpper()).ToListAsync();
        }

        public async Task<DeveloperModel?> GetDeveloperAsync(int id)
        {
            return await _context.DeveloperModel.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> RemoveDeveloperAsync(int id)
        {
            var developer = await _context.DeveloperModel.FindAsync(id);
            if (developer == null)
            {
                return false;
            }
            _context.DeveloperModel.Remove(developer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DeveloperModel?> UpdateDeveloperAsync(DeveloperModel developer)
        {
            developer.Password = _passwordHasher.Hash(developer.Password);
            if (!DeveloperExists(developer.Id))
            {
                return null;
            }
            else
            {
                try
                {
                    _context.Entry(developer).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
            }
            return developer;
        }
        public bool DeveloperExists(int id)
        {
            return _context.DeveloperModel.Any(e => e.Id == id);
        }
    }
}
