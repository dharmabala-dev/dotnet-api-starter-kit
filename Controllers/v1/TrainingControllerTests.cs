using APIStarterX.Controllers.v1;
using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace APIStarterX.Tests.Controllers.v1
{
    public class TrainingControllerTests
    {
        private readonly Mock<ITrainingService> _mockTrainingService;
        private readonly Mock<IDeveloperService> _mockDeveloperService;
        private readonly TrainingController _controller;

        public TrainingControllerTests()
        {
            _mockTrainingService = new Mock<ITrainingService>();
            _mockDeveloperService = new Mock<IDeveloperService>();
            _controller = new TrainingController(_mockTrainingService.Object, _mockDeveloperService.Object);
        }

        [Fact]
        public async Task GetTrainingModel_ReturnsListOfTrainings()
        {
            // Arrange
            var trainings = new List<TrainingModel>
            {
                new TrainingModel { Id = 1, ModuleName = "C#", DeveloperId = 1 },
                new TrainingModel { Id = 2, ModuleName = "React", DeveloperId = 2 }
            };
            _mockTrainingService.Setup(s => s.GetAllTrainingsAsync()).ReturnsAsync(trainings);

            // Act
            var result = await _controller.GetTrainingModel();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<TrainingModel>>(okResult.Value);
            Assert.Equal(2, ((List<TrainingModel>)returnValue).Count);
        }

        [Fact]
        public async Task GetTrainingModel_ById_ReturnsTraining_WhenFound()
        {
            // Arrange
            var training = new TrainingModel { Id = 1, ModuleName = "C#", DeveloperId = 1 };
            _mockTrainingService.Setup(s => s.GetTrainingAsync(1)).ReturnsAsync(training);

            // Act
            var result = await _controller.GetTrainingModel(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<TrainingModel>>(result);
            Assert.Equal(training, okResult.Value);
        }

        [Fact]
        public async Task PostTrainingModel_ReturnsCreatedTraining()
        {
            // Arrange
            var training = new TrainingModel { Id = 1, ModuleName = "C#", DeveloperId = 1 };
            _mockDeveloperService.Setup(d => d.DeveloperExists(1)).Returns(true);
            _mockTrainingService.Setup(t => t.CreateTrainingAsync(training)).ReturnsAsync(training);

            // Act
            var result = await _controller.PostTrainingModel(training);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var createdTraining = Assert.IsType<TrainingModel>(createdResult.Value);
            Assert.Equal(training.Id, createdTraining.Id);
        }

        [Fact]
        public async Task PutTrainingModel_UpdatesTrainingAndReturnsIt()
        {
            // Arrange
            var training = new TrainingModel { Id = 1, ModuleName = "C#", DeveloperId = 1 };
            _mockDeveloperService.Setup(d => d.DeveloperExists(training.DeveloperId)).Returns(true);
            _mockTrainingService.Setup(t => t.UpdateTrainingAsync(training)).ReturnsAsync(training);

            // Act
            var result = await _controller.PutTrainingModel(1, training);

            // Assert
            var updated = Assert.IsType<TrainingModel>(result.Value);
            Assert.Equal(training.Id, updated.Id);
        }

        [Fact]
        public async Task DeleteTrainingModel_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            _mockTrainingService.Setup(s => s.RemoveTrainingAsync(1)).ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteTrainingModel(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Training deleted", okResult.Value);
        }
    }
}
