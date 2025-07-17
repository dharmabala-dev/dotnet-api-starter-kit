using APIStarterX.Data;
using APIStarterX.Models;
using Microsoft.EntityFrameworkCore;

namespace APIStarterX.Services
{
    public class TrainingService : ITrainingService
    {
        private readonly AppDbContext _context;
        public TrainingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TrainingModel?> CreateTrainingAsync(TrainingModel training)
        {
            if (training.Id == 0)
            {
                var lastTraining = await _context.TrainingModel.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                if (lastTraining == null)
                {
                    training.Id = 1;
                }
                else
                {
                    training.Id = lastTraining.Id + 1;
                }
            }
            else
            {
                if (TrainingExists(training.Id))
                {
                    return null;
                }
            }
            _context.TrainingModel.Add(training);
            await _context.SaveChangesAsync();
            return training;
        }

        public async Task<IEnumerable<TrainingModel>> GetAllTrainingsAsync()
        {
            return await _context.TrainingModel.ToListAsync();
        }
        public async Task<IEnumerable<TrainingModel>> GetTrainingsByUserAsync(int user_id)
        {
            return await _context.TrainingModel.Where(t => t.DeveloperId == user_id).ToListAsync();
        }

        public async Task<TrainingModel?> GetTrainingAsync(int id)
        {
            return await _context.TrainingModel.FindAsync(id);
        }

        public async Task<bool> RemoveTrainingAsync(int id)
        {
            var training = await _context.TrainingModel.FindAsync(id);
            if (training == null)
            {
                return false;
            }
            _context.TrainingModel.Remove(training);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TrainingModel?> UpdateTrainingAsync(TrainingModel training)
        {
            if (!TrainingExists(training.Id))
            {
                return null;
            }
            else
            {
                try
                {
                    _context.Entry(training).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
            }
            return training;
        }
        private bool TrainingExists(int id)
        {
            return _context.TrainingModel.Any(e => e.Id == id);
        }
    }
}
