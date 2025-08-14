using ApiStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiStarterX.Controllers.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        // POST: api/v1/registration/{eventId}
        [HttpPost("{eventId}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> RegisterForEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            try
            {
                var registration = await _registrationService.RegisterUserAsync(eventId, userId);
                return Ok(registration);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/v1/registration/my
        [HttpGet("my")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyRegistrations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var registrations = await _registrationService.GetRegistrationsByUserAsync(userId);
            return Ok(registrations);
        }

        // GET: api/v1/registration/event/{eventId}
        [HttpGet("event/{eventId}")]
        [Authorize(Roles = "Admin,Organizer")]
        public async Task<IActionResult> GetEventRegistrations(int eventId)
        {
            var registrations = await _registrationService.GetRegistrationsByEventAsync(eventId);
            return Ok(registrations);
        }
    }
}
