using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIStarterX.Controllers.v2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        private readonly ITrainingService _trainingService;
        private readonly IDeveloperService _developerService;

        public TrainingController(ITrainingService trainingService, IDeveloperService developerService)
        {
            _trainingService = trainingService;
            _developerService = developerService;
        }

        // GET: api/Training
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingModel>>> GetTrainingModel([FromQuery(Name = "user_id")] string? userId)
        {
            IEnumerable<TrainingModel> trainings;

            if (int.TryParse(userId, out var user_id))
            {
                trainings = await _trainingService.GetTrainingsByUserAsync(user_id);
            }
            else
            {
                trainings = await _trainingService.GetAllTrainingsAsync();
            }

            return Ok(trainings);
        }

        // GET: api/Training/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingModel>> GetTrainingModel(int id)
        {
            var training = await _trainingService.GetTrainingAsync(id);

            if (training == null)
            {
                throw new KeyNotFoundException($"Training module with ID {id} not found");
            }

            return training;
        }

        // PUT: api/Training/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<ActionResult<TrainingModel>> PutTrainingModel(int id, TrainingModel training)
        {
            if (training.Id == 0)
            {
                training.Id = id;
            }

            if (id != training.Id)
            {
                throw new ArgumentException($"The Id '{training.Id}' sent in the request body doesn't match with the Id '{id}' specified in the URL");
            }

            if (!_developerService.DeveloperExists(training.DeveloperId))
            {
                throw new KeyNotFoundException($"Developer with ID {training.DeveloperId} not found");
            }

            var updated = await _trainingService.UpdateTrainingAsync(training);

            if (updated == null)
            {
                throw new KeyNotFoundException($"Training module with ID {training.Id} not found");
            }

            return updated;
        }

        // POST: api/Training
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TrainingModel>> PostTrainingModel(TrainingModel training)
        {
            if (!_developerService.DeveloperExists(training.DeveloperId))
            {
                throw new KeyNotFoundException($"Developer with ID {training.DeveloperId} not found");
            }

            var created = await _trainingService.CreateTrainingAsync(training);

            if (created == null)
            {
                throw new ArgumentException($"Training module with ID {training.Id} already exists");
            }

            return CreatedAtAction("GetTrainingModel", new { id = created.Id }, created);
        }

        // DELETE: api/Training/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainingModel(int id)
        {
            var deleted = await _trainingService.RemoveTrainingAsync(id);

            if (!deleted)
            {
                throw new KeyNotFoundException($"Training module with ID {id} not found");
            }

            return Ok("Training deleted");
        }
    }
}
