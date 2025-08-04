using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface IDeveloperService
    {
        Task<IEnumerable<Course>> GetAllDevelopersAsync();
        Task<IEnumerable<Course>> GetDevelopersByRoleAsync(string role);
        Task<Course?> GetDeveloperAsync(int id);
        Task<Course?> UpdateDeveloperAsync(Course developer);
        Task<Course?> CreateDeveloperAsync(Course developer);
        Task<bool> RemoveDeveloperAsync(int id);
        bool DeveloperExists(int id);
    }
}
