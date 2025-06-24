/*using Microsoft.AspNetCore.Mvc;
using ApiStarterX.Data;
using ApiStarterX.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiStarterX.Controllers
{
    [ApiController]
    [Route("api/v1/developers")] // API Version 1 route
    public class DeveloperController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeveloperController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/developers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Developer>>> GetDevelopers()
        {
            return await _context.Developers.Include(d => d.Trainings).ToListAsync();
        }

        // GET: api/v1/developers/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Developer>> GetDeveloper(int id)
        {
            var developer = await _context.Developers.Include(d => d.Trainings)
                                                     .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null)
                return NotFound();

            return developer;
        }

        // POST: api/v1/developers
        [HttpPost]
        public async Task<ActionResult<Developer>> CreateDeveloper(Developer developer)
        {
            _context.Developers.Add(developer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDeveloper), new { id = developer.Id }, developer);
        }

        // PUT: api/v1/developers/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeveloper(int id, Developer developer)
        {
            if (id != developer.Id)
                return BadRequest();

            var existing = await _context.Developers.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.FullName = developer.FullName;
            existing.Email = developer.Email;
            existing.Role = developer.Role;
            existing.DateOfJoining = developer.DateOfJoining;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/v1/developers/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeveloper(int id)
        {
            var developer = await _context.Developers.FindAsync(id);
            if (developer == null)
                return NotFound();

            _context.Developers.Remove(developer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
*/

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ApiStarterX.Data;
using ApiStarterX.Models;

namespace ApiStarterX.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/developers")]
    public class DeveloperController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeveloperController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Developer>>> GetDevelopers()
        {
            return await _context.Developers.Include(d => d.Trainings).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Developer>> GetDeveloper(int id)
        {
            var developer = await _context.Developers.Include(d => d.Trainings)
                                                     .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null)
                return NotFound();

            return developer;
        }

        [HttpPost]
        public async Task<ActionResult<Developer>> CreateDeveloper(Developer developer)
        {
            _context.Developers.Add(developer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDeveloper), new { id = developer.Id }, developer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeveloper(int id, Developer developer)
        {
            if (id != developer.Id)
                return BadRequest();

            var existing = await _context.Developers.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.FullName = developer.FullName;
            existing.Email = developer.Email;
            existing.Role = developer.Role;
            existing.DateOfJoining = developer.DateOfJoining;
            existing.Password = developer.Password;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeveloper(int id)
        {
            var developer = await _context.Developers.FindAsync(id);
            if (developer == null)
                return NotFound();

            _context.Developers.Remove(developer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("secured")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetProtectedData()
        {
            return Ok("You accessed a protected Admin-only endpoint!");
        }
    }
}

