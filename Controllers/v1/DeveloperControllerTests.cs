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
    public class DeveloperControllerTests
    {
        private readonly Mock<IDeveloperService> _mockService;
        private readonly DeveloperController _controller;

        public DeveloperControllerTests()
        {
            _mockService = new Mock<IDeveloperService>();
            _controller = new DeveloperController(_mockService.Object);
        }

        [Fact]
        public async Task GetDeveloperModel_ReturnsAllDevelopers()
        {
            // Arrange
            var devs = new List<DeveloperModel> {
                new DeveloperModel { Id = 1, FullName = "Ranjith", Email = "test@example.com", Password = "pass" }
            };
            _mockService.Setup(s => s.GetAllDevelopersAsync()).ReturnsAsync(devs);

            // Act
            var result = await _controller.GetDeveloperModel();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<DeveloperModel>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task GetDeveloperModel_ById_ReturnsDeveloper()
        {
            var dev = new DeveloperModel { Id = 1, FullName = "Test" };
            _mockService.Setup(s => s.GetDeveloperAsync(1)).ReturnsAsync(dev);

            var result = await _controller.GetDeveloperModel(1);

            var model = Assert.IsType<DeveloperModel>(result.Value);
            Assert.Equal(1, model.Id);
        }

        [Fact]
        public async Task GetDeveloperModel_ById_Throws_WhenNotFound()
        {
            _mockService.Setup(s => s.GetDeveloperAsync(999)).ReturnsAsync((DeveloperModel?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.GetDeveloperModel(999));
        }

        [Fact]
        public async Task PostDeveloperModel_ReturnsCreatedDeveloper()
        {
            var newDev = new DeveloperModel { FullName = "New Dev", Email = "dev@example.com", Password = "123" };
            var createdDev = new DeveloperModel { Id = 5, FullName = "New Dev", Email = "dev@example.com", Password = "hashed" };
            _mockService.Setup(s => s.CreateDeveloperAsync(newDev)).ReturnsAsync(createdDev);

            var result = await _controller.PostDeveloperModel(newDev);

            var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
            var model = Assert.IsType<DeveloperModel>(createdAt.Value);
            Assert.Equal(5, model.Id);
        }

        [Fact]
        public async Task PutDeveloperModel_ReturnsUpdatedDeveloper()
        {
            var updateDev = new DeveloperModel { Id = 1, FullName = "Updated Dev", Email = "update@example.com", Password = "newpass" };
            _mockService.Setup(s => s.UpdateDeveloperAsync(updateDev)).ReturnsAsync(updateDev);

            var result = await _controller.PutDeveloperModel(1, updateDev);

            var model = Assert.IsType<DeveloperModel>(result.Value);
            Assert.Equal("Updated Dev", model.FullName);
        }

        [Fact]
        public async Task DeleteDeveloperModel_ReturnsOk_WhenDeleted()
        {
            _mockService.Setup(s => s.RemoveDeveloperAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteDeveloperModel(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Developer deleted", ok.Value);
        }

        [Fact]
        public async Task DeleteDeveloperModel_Throws_WhenNotFound()
        {
            _mockService.Setup(s => s.RemoveDeveloperAsync(99)).ReturnsAsync(false);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.DeleteDeveloperModel(99));
        }
        [Fact]
        public async Task PutDeveloperModel_IdMismatch_ThrowsArgumentException()
        {
            // Arrange
            var mockService = new Mock<IDeveloperService>();
            var controller = new DeveloperController(mockService.Object);

            int urlId = 1;
            var dev = new DeveloperModel
            {
                Id = 2, // Mismatch ID
                FullName = "Mismatch Dev",
                Email = "mismatch@example.com",
               
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                controller.PutDeveloperModel(urlId, dev)
            );

            Assert.Equal("The Id '2' sent in the request body doesn't match with the Id '1' specified in the URL", exception.Message);
        }


    }
}
