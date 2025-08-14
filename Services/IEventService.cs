using ApiStarterX.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventModel>> GetAllAsync();
        Task<EventModel?> GetByIdAsync(int id);
        Task<EventModel> CreateAsync(EventModel ev);
        Task<bool> UpdateAsync(int id, EventModel ev);
        Task<bool> DeleteAsync(int id);
    }
}
