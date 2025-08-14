using ApiStarterX.Models;

namespace ApiStarterX.Services
{
    public interface IRegistrationService
    {
        Task<Registration> RegisterUserAsync(int eventId, string userId);
        Task<IEnumerable<Registration>> GetRegistrationsByUserAsync(string userId);
        Task<IEnumerable<Registration>> GetRegistrationsByEventAsync(int eventId);
    }
}
