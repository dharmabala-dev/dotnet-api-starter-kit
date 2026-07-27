using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface ITrainingService
    {
        Task<IEnumerable<TrainingModel>> GetAllTrainingsAsync();
        Task<IEnumerable<TrainingModel>> GetTrainingsByUserAsync(int user_id);
        Task<TrainingModel?> GetTrainingAsync(int id);
        Task<TrainingModel?> UpdateTrainingAsync(TrainingModel training);
        Task<TrainingModel?> CreateTrainingAsync(TrainingModel training);
        Task<bool> RemoveTrainingAsync(int id);
    }
}
