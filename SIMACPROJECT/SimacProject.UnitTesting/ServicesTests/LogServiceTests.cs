using Xunit;
using Moq;
using BusinessLogicLayer.Services;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Domain;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace SimacProject.UnitTesting.ServicesTests
{
    public class LogServiceTests
    {
        private readonly LogService _logService;
        private readonly Mock<ILogRepository> _mockLogRepository;
        private readonly Mock<ILogger<LogService>> _mockLogger;

        public LogServiceTests()
        {
            _mockLogRepository = new Mock<ILogRepository>();
            _mockLogger = new Mock<ILogger<LogService>>();

            _logService = new LogService(_mockLogRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GenerateRandomLogAsync_ShouldReturnLog_WhenRepositoryReturnsLog()
        {
            // Arrange
            var expectedLog = new LogModel
            {
                Id = 1,
                Action = "TestAction",
                LogTime = DateTime.UtcNow
            };

            _mockLogRepository
                .Setup(repo => repo.GenerateRandomLogAsync())
                .ReturnsAsync(expectedLog);

            // Act
            var result = await _logService.GenerateRandomLogAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedLog.Id, result.Id);
            Assert.Equal(expectedLog.Action, result.Action);
            Assert.Equal(expectedLog.LogTime, result.LogTime);
        }

        [Fact]
        public async Task GenerateRandomLogAsync_ShouldLogErrorAndThrow_WhenRepositoryThrowsException()
        {
            // Arrange
            var exception = new Exception("Database error");

            _mockLogRepository
                .Setup(repo => repo.GenerateRandomLogAsync())
                .ThrowsAsync(exception);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _logService.GenerateRandomLogAsync());
            Assert.Equal(exception, ex);

            // Verify that LogError was called
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error generating random log")),
                    exception,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}
