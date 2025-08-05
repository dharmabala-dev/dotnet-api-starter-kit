using APIStarterX.Controllers.v2;
using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace APIStarterX.Tests.Controllers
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
        public async Task GetTrainingModel_WithUserId_ReturnsTrainingsForUser()
        {
            var trainings = new List<TrainingModel> { new TrainingModel { Id = 1, DeveloperId = 1 } };
            _mockTrainingService.Setup(s => s.GetTrainingsByUserAsync(1)).ReturnsAsync(trainings);

            var result = await _controller.GetTrainingModel("1");

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(trainings, okResult.Value);
        }

        [Fact]
        public async Task PutTrainingModel_ValidRequest_UpdatesTraining()
        {
            var training = new TrainingModel { Id = 1, DeveloperId = 1 };
            _mockDeveloperService.Setup(s => s.DeveloperExists(1)).Returns(true);
            _mockTrainingService.Setup(s => s.UpdateTrainingAsync(training)).ReturnsAsync(training);

            var result = await _controller.PutTrainingModel(1, training);

            var ok = Assert.IsType<TrainingModel>(result.Value);
            Assert.Equal(1, ok.Id);
        }

        [Fact]
        public async Task PostTrainingModel_ValidRequest_ReturnsCreatedTraining()
        {
            var training = new TrainingModel { Id = 0, DeveloperId = 1 };
            var createdTraining = new TrainingModel { Id = 10, DeveloperId = 1 };

            _mockDeveloperService.Setup(s => s.DeveloperExists(1)).Returns(true);
            _mockTrainingService.Setup(s => s.CreateTrainingAsync(training)).ReturnsAsync(createdTraining);

            var result = await _controller.PostTrainingModel(training);

            var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedTraining = Assert.IsType<TrainingModel>(createdAt.Value);
            Assert.Equal(10, returnedTraining.Id);
        }

        [Fact]
        public async Task DeleteTrainingModel_ValidId_ReturnsOk()
        {
            _mockTrainingService.Setup(s => s.RemoveTrainingAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteTrainingModel(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Training deleted", okResult.Value);
        }

        [Fact]
        public async Task DeleteTrainingModel_InvalidId_ThrowsKeyNotFound()
        {
            _mockTrainingService.Setup(s => s.RemoveTrainingAsync(99)).ReturnsAsync(false);

            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _controller.DeleteTrainingModel(99));

            Assert.Contains("not found", exception.Message);
        }
    }
}
