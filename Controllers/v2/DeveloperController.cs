using APIStarterX.Data;
using APIStarterX.Models;
using APIStarterX.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIStarterX.Controllers.v2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    [ApiController]
    [Authorize]
    public class DeveloperController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public DeveloperController(AppDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // GET: api/DeveloperModel
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeveloperModel>>> GetDeveloperModel()
        {
            return await _context.DeveloperModel.ToListAsync();
        }

        // GET: api/DeveloperModel/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DeveloperModel>> GetDeveloperModel(int id)
        {
            var developerModel = await _context.DeveloperModel.FindAsync(id);

            if (developerModel == null)
            {
                throw new KeyNotFoundException($"Developer with ID {id} not found");
            }

            return developerModel;
        }

        // PUT: api/DeveloperModel/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDeveloperModel(int id, DeveloperModel developerModel)
        {
            if (id != developerModel.Id)
            {
                throw new ArgumentException($"The Id '{developerModel.Id}' sent in the request body doesn't match with the Id '{id}' specified in the URL");
            }

            developerModel.Password = _passwordHasher.Hash(developerModel.Password);
            _context.Entry(developerModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeveloperModelExists(id))
                {
                    throw new KeyNotFoundException($"Developer with ID {id} not found");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/DeveloperModel
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DeveloperModel>> PostDeveloperModel(DeveloperModel developerModel)
        {
            developerModel.Password = _passwordHasher.Hash(developerModel.Password);
            _context.DeveloperModel.Add(developerModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDeveloperModel", new { id = developerModel.Id }, developerModel);
        }

        // DELETE: api/DeveloperModel/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeveloperModel(int id)
        {
            var developerModel = await _context.DeveloperModel.FindAsync(id);
            if (developerModel == null)
            {
                throw new KeyNotFoundException($"Developer with ID {id} not found");
            }

            _context.DeveloperModel.Remove(developerModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DeveloperModelExists(int id)
        {
            return _context.DeveloperModel.Any(e => e.Id == id);
        }
    }
}
