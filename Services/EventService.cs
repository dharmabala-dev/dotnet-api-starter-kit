using ApiStarterX.Data;
using ApiStarterX.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _ctx;
        public EventService(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<EventModel>> GetAllAsync() => await _ctx.Events.ToListAsync();
        public async Task<EventModel?> GetByIdAsync(int id) => await _ctx.Events.FindAsync(id);

        public async Task<EventModel> CreateAsync(EventModel ev)
        {
            _ctx.Events.Add(ev);
            await _ctx.SaveChangesAsync();
            return ev;
        }


        public async Task<bool> UpdateAsync(int id, EventModel ev)
        {
            var existing = await _ctx.Events.FindAsync(id);
            if (existing == null) return false;
            existing.Name = ev.Name;
            existing.Date = ev.Date;
            existing.Location = ev.Location;
            await _ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _ctx.Events.FindAsync(id);
            if (existing == null) return false;
            _ctx.Events.Remove(existing);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
