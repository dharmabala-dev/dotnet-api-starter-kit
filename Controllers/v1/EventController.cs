using ApiStarterX.Models;
using ApiStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using YourNamespace.Models;

namespace ApiStarterX.Controllers.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EventController : ControllerBase
    {
        //private readonly IEventService _events;
        private readonly IAuditService _audit;
        private readonly IEventService _eventService;

        //public EventController(IEventService eventService)
        //{
        //    _eventService = eventService;
        //}
        public EventController(IEventService eventService,/*IEventService events,*/ IAuditService audit)
        {
            //_events = events;
            _eventService = eventService;
            _audit = audit;
           
        }

        [HttpGet]
        //public async Task<IActionResult> GetAll() => Ok(await _events.GetAllAsync());
        public async Task<IActionResult> GetAll() => Ok(await _eventService.GetAllAsync());
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            //var ev = await _events.GetByIdAsync(id);
            var ev = await _eventService.GetByIdAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        // create: Admin or Organizer
        [Authorize(Roles = "Organizer")]
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventCreateRequest request)
        {


            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int createdByUserId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            var eventEntity = new EventModel
            {
                Name = request.Name,
                Date = request.Date,
                Location = request.Location,
                CreatedByUserId = createdByUserId
            };

            var createdEvent = await _eventService.CreateAsync(eventEntity);
            return Ok(createdEvent);
        }


        // update: Admin or Organizer(owner)
        [Authorize(Roles = "Admin,Organizer")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EventModel ev)
        {
            //var existing = await _events.GetByIdAsync(id);
            var existing = await _eventService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // if organizer, must be owner
            if (User.IsInRole("Organizer"))
            {
                var userIdStr = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
                var uid = int.TryParse(userIdStr, out var t) ? t : 0;
                if (existing.CreatedByUserId != uid && !User.IsInRole("Admin"))
                    return Forbid();
            }
            var ok = await _eventService.UpdateAsync(id, ev);
            //var ok = await _events.UpdateAsync(id, ev);
            if (!ok) return NotFound();

            var userName = User.Identity?.Name ?? "system";
            await _audit.LogAsync(userName, "UPDATE", nameof(EventModel), id.ToString(), $"Updated {ev.Name}");
            return NoContent();
        }

        // delete: Admin or Organizer(owner)
        [Authorize(Roles = "Admin,Organizer")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _eventService.GetByIdAsync(id);
            //var existing = await _events.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (User.IsInRole("Organizer"))
            {
                var userIdStr = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
                var uid = int.TryParse(userIdStr, out var t) ? t : 0;
                if (existing.CreatedByUserId != uid && !User.IsInRole("Admin"))
                    return Forbid();
            }
            var ok = await _eventService.DeleteAsync(id);
            //var ok = await _events.DeleteAsync(id);
            if (!ok) return NotFound();

            var userName = User.Identity?.Name ?? "system";
            await _audit.LogAsync(userName, "DELETE", nameof(EventModel), id.ToString(), $"Deleted {existing.Name}");
            return NoContent();
        }

        // register for event (user only) - we'll add registration later
        [Authorize(Roles = "User")]
        [HttpPost("{id}/register")]
        public async Task<IActionResult> RegisterForEvent(int id)
        {
            // placeholder: registration implementation will go here (next step)
            return StatusCode(501, "Registration endpoint not implemented yet");
        }
    }
}
