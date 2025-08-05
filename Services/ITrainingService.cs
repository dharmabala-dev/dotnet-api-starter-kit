using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface ITrainingService
    {
        Task<IEnumerable<Enrollment>> GetAllTrainingsAsync();
        Task<IEnumerable<Enrollment>> GetTrainingsByUserAsync(int user_id);
        Task<Enrollment?> GetTrainingAsync(int id);
        Task<Enrollment?> UpdateTrainingAsync(Enrollment training);
        Task<Enrollment?> CreateTrainingAsync(Enrollment training);
        Task<bool> RemoveTrainingAsync(int id);
    }
}
