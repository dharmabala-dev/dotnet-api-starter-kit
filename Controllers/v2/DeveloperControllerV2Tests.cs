using APIStarterX.Controllers.v2;
using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace APIStarterX.Tests.Controllers.v2
{
    public class DeveloperControllerV2Tests
    {
        private readonly Mock<IDeveloperService> _mockService;
        private readonly DeveloperController _controller;

        public DeveloperControllerV2Tests()
        {
            _mockService = new Mock<IDeveloperService>();
            _controller = new DeveloperController(_mockService.Object);
        }

        [Fact]
        public async Task GetDeveloperModel_WithRole_ReturnsFilteredDevelopers()
        {
            // Arrange
            var role = "Admin";
            var developers = new List<DeveloperModel>
            {
                new DeveloperModel { Id = 1, FullName = "Alice", Role = "Admin" },
                new DeveloperModel { Id = 2, FullName = "Bob", Role = "Admin" }
            };

            _mockService.Setup(s => s.GetDevelopersByRoleAsync(role))
                        .ReturnsAsync(developers);

            // Act
            var result = await _controller.GetDeveloperModel(role);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedDevs = Assert.IsAssignableFrom<IEnumerable<DeveloperModel>>(okResult.Value);
            Assert.Equal(2, returnedDevs.Count());
        }

        [Fact]
        public async Task GetDeveloperModel_WithoutRole_ReturnsAllDevelopers()
        {
            // Arrange
            var developers = new List<DeveloperModel>
            {
                new DeveloperModel { Id = 1, FullName = "Alice", Role = "Admin" },
                new DeveloperModel { Id = 2, FullName = "Charlie", Role = "User" }
            };

            _mockService.Setup(s => s.GetAllDevelopersAsync())
                        .ReturnsAsync(developers);

            // Act
            var result = await _controller.GetDeveloperModel(null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedDevs = Assert.IsAssignableFrom<IEnumerable<DeveloperModel>>(okResult.Value);
            Assert.Equal(2, returnedDevs.Count());
        }

        [Fact]
        public async Task PutDeveloperModel_NonAdminChangingRole_ThrowsUnauthorizedAccess()
        {
            // Arrange
            var userId = 1;
            var existing = new DeveloperModel { Id = 1, FullName = "John", Role = "User" };
            var updated = new DeveloperModel { Id = 1, FullName = "John", Role = "Admin" };

            _mockService.Setup(s => s.GetDeveloperAsync(userId))
                        .ReturnsAsync(existing);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                _controller.PutDeveloperModel(userId, updated));
        }
    }
}
