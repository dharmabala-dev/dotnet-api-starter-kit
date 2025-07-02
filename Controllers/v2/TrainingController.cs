using APIStarterX.Data;
using APIStarterX.Models;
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
    [Authorize(Policy = "Admin")]
    public class TrainingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Training
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingModel>>> GetTrainingModel()
        {
            return await _context.TrainingModel.ToListAsync();
        }

        // GET: api/Training/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingModel>> GetTrainingModel(int id)
        {
            var trainingModel = await _context.TrainingModel.FindAsync(id);

            if (trainingModel == null)
            {
                throw new KeyNotFoundException($"Training Module with ID {id} not found");
            }

            return trainingModel;
        }

        // PUT: api/Training/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTrainingModel(int id, TrainingModel trainingModel)
        {
            if (id != trainingModel.Id)
            {
                throw new ArgumentException($"The Id '{trainingModel.Id}' sent in the request body doesn't match with the Id '{id}' specified in the URL");
            }

            _context.Entry(trainingModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrainingModelExists(id))
                {
                    throw new KeyNotFoundException($"Training Module with ID {id} not found");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Training
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TrainingModel>> PostTrainingModel(TrainingModel trainingModel)
        {
            _context.TrainingModel.Add(trainingModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTrainingModel", new { id = trainingModel.Id }, trainingModel);
        }

        // DELETE: api/Training/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainingModel(int id)
        {
            var trainingModel = await _context.TrainingModel.FindAsync(id);
            if (trainingModel == null)
            {
                throw new KeyNotFoundException($"Training Module with ID {id} not found");
            }

            _context.TrainingModel.Remove(trainingModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TrainingModelExists(int id)
        {
            return _context.TrainingModel.Any(e => e.Id == id);
        }
    }
}
