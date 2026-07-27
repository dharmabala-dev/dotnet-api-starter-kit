using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface IDeveloperService
    {
        Task<IEnumerable<DeveloperModel>> GetAllDevelopersAsync();
        Task<IEnumerable<DeveloperModel>> GetDevelopersByRoleAsync(string role);
        Task<DeveloperModel?> GetDeveloperAsync(int id);
        Task<DeveloperModel?> UpdateDeveloperAsync(DeveloperModel developer);
        Task<DeveloperModel?> CreateDeveloperAsync(DeveloperModel developer);
        Task<bool> RemoveDeveloperAsync(int id);
        bool DeveloperExists(int id);
    }
}
