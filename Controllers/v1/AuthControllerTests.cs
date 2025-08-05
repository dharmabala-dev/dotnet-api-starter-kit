using APIStarterX.Controllers.v1;
using APIStarterX.Models;
using APIStarterX.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace APIStarterX.Tests.Controllers.v1
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _controller = new AuthController(_authServiceMock.Object);
        }

        [Fact]
        public async Task Login_ReturnsOk_WithValidCredentials()
        {
            // Arrange
            var request = new LoginRequestModel
            {
                UserName = "admin@psiog.com",
                Password = "Admin@123"
            };

            var expectedResponse = new LoginResponseModel
            {
                AccessToken = "fake-jwt-token",
                UserName = request.UserName,
                ExpiresIn = 1800
            };

            var mockAuthService = new Mock<IAuthService>();
            mockAuthService
                .Setup(x => x.Authenticate(It.IsAny<LoginRequestModel>()))
                .ReturnsAsync(expectedResponse);

            var controller = new AuthController(mockAuthService.Object);

            // Act
            var result = await controller.Login(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var actualResponse = Assert.IsType<LoginResponseModel>(okResult.Value);
            Assert.Equal(expectedResponse.UserName, actualResponse.UserName);
            Assert.Equal(expectedResponse.AccessToken, actualResponse.AccessToken);
        }

    }
}
