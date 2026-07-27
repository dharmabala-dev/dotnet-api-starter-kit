using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace APIStarterX.Controllers.v2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class DeveloperController : ControllerBase
    {
        private readonly IDeveloperService _developerService;

        public DeveloperController(IDeveloperService developerService)
        {
            _developerService = developerService;
        }

        // GET: api/DeveloperModel
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeveloperModel>>> GetDeveloperModel([FromQuery(Name = "role")] string? role)
        {
            IEnumerable<DeveloperModel> developers;

            if (role != null)
            {
                developers = await _developerService.GetDevelopersByRoleAsync(role);
            }
            else
            {
                developers = await _developerService.GetAllDevelopersAsync();
            }

            return Ok(developers);
        }

        // GET: api/DeveloperModel/5
        [HttpGet("{user_id}")]
        public async Task<ActionResult<DeveloperModel>> GetDeveloperModel(int user_id)
        {
            var developer = await _developerService.GetDeveloperAsync(user_id);

            if (developer == null)
            {
                throw new KeyNotFoundException($"Developer with ID {user_id} not found");
            }

            return developer;
        }

        // PUT: api/DeveloperModel/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{user_id}")]
        public async Task<ActionResult<DeveloperModel>> PutDeveloperModel(int user_id, DeveloperModel developer)
        {
            if (developer.Id == 0)
            {
                developer.Id = user_id;
            }

            if (user_id != developer.Id)
            {
                throw new ArgumentException($"The Id '{developer.Id}' sent in the request body doesn't match with the Id '{user_id}' specified in the URL");
            }

            var existing = await _developerService.GetDeveloperAsync(user_id);

            if(existing != null && existing.Role.Trim().ToUpper() != "ADMIN" && existing.Role != developer.Role)
            {
                throw new UnauthorizedAccessException("Insufficient permissions");
            }

            var updated = await _developerService.UpdateDeveloperAsync(developer);

            if (updated == null)
            {
                throw new KeyNotFoundException($"Developer with ID {developer.Id} not found");
            }

            return updated;
        }

        // POST: api/DeveloperModel
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DeveloperModel>> PostDeveloperModel(DeveloperModel developer)
        {
            var created = await _developerService.CreateDeveloperAsync(developer);

            if (created == null)
            {
                throw new ArgumentException($"Developer with ID {developer.Id} already exists");
            }

            return CreatedAtAction("GetDeveloperModel", new { id = created.Id }, created);
        }

        // DELETE: api/DeveloperModel/5
        [HttpDelete("{user_id}")]
        public async Task<IActionResult> DeleteDeveloperModel(int user_id)
        {
            var deleted = await _developerService.RemoveDeveloperAsync(user_id);

            if (!deleted)
            {
                throw new KeyNotFoundException($"Developer with ID {user_id} not found");
            }

            return Ok("Developer deleted");
        }
    }
}
