using ApiStarterX.Data;
using ApiStarterX.Models;
using ApiStarterX.Services;
using Microsoft.EntityFrameworkCore;

namespace ApiStarterX.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Registration> RegisterUserAsync(int eventId, string userId)
        {
            // Check if already registered
            var existing = await _context.Registrations
                .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);

            if (existing != null)
                throw new InvalidOperationException("User already registered for this event.");

            var registration = new Registration
            {
                EventId = eventId,
                UserId = userId,
                RegisteredAt = DateTime.UtcNow
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return registration;
        }

        public async Task<IEnumerable<Registration>> GetRegistrationsByUserAsync(string userId)
        {
            return await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Registration>> GetRegistrationsByEventAsync(int eventId)
        {
            return await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.EventId == eventId)
                .ToListAsync();
        }
    }
}
