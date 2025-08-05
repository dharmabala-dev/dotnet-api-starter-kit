using APIStarterX.Controllers.v1;
using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace APIStarterX.Tests.Controllers.v1
{
    public class AuditControllerTests
    {
        [Fact]
        public async Task GetAuditLogs_ReturnsOkResult_WithListOfLogs()
        {
            // Arrange
            var mockService = new Mock<IAuditService>();

            var mockLogs = new List<AuditLogModel>
            {
                new AuditLogModel
                {
                    Id = 1,
                    UserId = 10,
                    CreatedAt = DateTime.UtcNow,
                    RequestInfo = new RequestInfo
                    {
                        Method = "GET",
                        Path = "/api/v1/audit/logs",
                        Query = ""
                    },
                    ResponseInfo = new ResponseInfo
                    {
                        StatusCode = 200,
                        Message = "Success"
                    }
                }
            };

            mockService.Setup(s => s.GetAllLogsAsync())
                       .ReturnsAsync(mockLogs);

            var controller = new AuditController(mockService.Object);

            // Act
            var result = await controller.GetAuditLogs();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<List<AuditLogModel>>(okResult.Value);
            Assert.Single(returnValue);
            Assert.Equal(1, returnValue[0].Id);
        }
    }
}
