using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace APIStarterX.Controllers.v1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class DeveloperController : ControllerBase
    {
        private readonly IDeveloperService _developerService;

        public DeveloperController(IDeveloperService developerService)
        {
            _developerService = developerService;
        }

        // GET: api/DeveloperModel
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeveloperModel>>> GetDeveloperModel()
        {
            var developers = await _developerService.GetAllDevelopersAsync();

            return Ok(developers);
        }

        // GET: api/DeveloperModel/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DeveloperModel>> GetDeveloperModel(int id)
        {
            var developer = await _developerService.GetDeveloperAsync(id);

            if (developer == null)
            {
                throw new KeyNotFoundException($"Developer with ID {id} not found");
            }

            var exists = _developerService.DeveloperExists(id);
            if (exists)
            {
                Log.Information($"Exist: {exists}");
            }

            return developer;
        }

        // PUT: api/DeveloperModel/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> PutDeveloperModel(int id, DeveloperModel developer)
        {
            if (developer.Id == 0)
            {
                developer.Id = id;
            }

            if (id != developer.Id)
            {
                throw new ArgumentException($"The Id '{developer.Id}' sent in the request body doesn't match with the Id '{id}' specified in the URL");
            }

            var updated = await _developerService.UpdateDeveloperAsync(developer);
            
            if (updated == null)
            {
                throw new KeyNotFoundException($"Developer with ID {developer.Id} not found");
            }

            return NoContent();
        }

        // POST: api/DeveloperModel
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Policy = "Admin")]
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
        [HttpDelete("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteDeveloperModel(int id)
        {
            var deleted = await _developerService.RemoveDeveloperAsync(id);

            if (!deleted)
            {
                throw new KeyNotFoundException($"Developer with ID {id} not found");
            }

            return NoContent();
        }
    }
}
