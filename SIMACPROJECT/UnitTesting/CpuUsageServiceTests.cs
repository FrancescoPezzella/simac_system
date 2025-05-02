using Moq;
using Moq.Protected;
using Xunit;
using BusinessLogicLayer.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Text.Json;
using BusinessLogicLayer.Models.DTOs;
using System.Threading;
using BusinessLogicLayer.Models.ViewModels;


namespace UnitTesting
{
    public class CpuUsageServiceTests
    {
        [Fact]
        public async Task GetCpuUsageAsync_ShouldReturnCpuUsage_WhenSuccessful()
        {
            // Arrange
            var cpuUsage = new CpuUsageViewModel
            {
                Timestamp = DateTime.Now,
                UsagePercentage = 75.5,
                Cores = 8,
                Critical = false
            };

            var mockResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(cpuUsage))
            };

            var mockHandler = new Mock<HttpMessageHandler>();

            mockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(mockResponse);

            var httpClient = new HttpClient(mockHandler.Object)
            {
                BaseAddress = new Uri("http://localhost")
            };

            var cpuUsageService = new CpuUsageService(httpClient);


            // Act
            var result = await cpuUsageService.GetCpuUsageAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cpuUsage.UsagePercentage, result?.UsagePercentage);
            Assert.Equal(cpuUsage.Cores, result?.Cores);
            Assert.Equal(cpuUsage.Critical, result?.Critical);
        }

        [Fact]
        public async Task GetCpuUsageAsync_ShouldReturnNull_WhenUnsuccessful()
        {
            // Arrange
            var mockResponse = new HttpResponseMessage(HttpStatusCode.BadRequest);

            var mockHandler = new Mock<HttpMessageHandler>();

            mockHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(mockResponse);

            var httpClient = new HttpClient(mockHandler.Object)
            {
                BaseAddress = new Uri("http://localhost")
            };

            var cpuUsageService = new CpuUsageService(httpClient);


            // Act
            var result = await cpuUsageService.GetCpuUsageAsync();

            // Assert
            Assert.Null(result);
        }
    }
}
