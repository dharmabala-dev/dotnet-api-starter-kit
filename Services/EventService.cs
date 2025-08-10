using ApiStarterX.Data;
using ApiStarterX.Models;
using ApiStarterX.Services;
using Microsoft.EntityFrameworkCore;

namespace ApiStarterX.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events.ToListAsync();
        }

        public async Task<Event> GetEventByIdAsync(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task<Event> CreateEventAsync(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }

        public async Task<bool> UpdateEventAsync(int id, Event updatedEvent)
        {
            var existing = await _context.Events.FindAsync(id);
            if (existing == null) return false;

            existing.Name = updatedEvent.Name;
            existing.Date = updatedEvent.Date;
            existing.Location = updatedEvent.Location;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var existing = await _context.Events.FindAsync(id);
            if (existing == null) return false;

            _context.Events.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
