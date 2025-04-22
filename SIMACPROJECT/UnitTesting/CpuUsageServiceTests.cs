using Moq;
using Xunit;
using BusinessLogicLayer.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Text.Json;
using BusinessLogicLayer.Models.DTOs;

namespace UnitTesting
{
    public class CpuUsageServiceTests
    {
        [Fact]
        public async Task GetCpuUsageAsync_ShouldReturnCpuUsage_WhenSuccessful()
        {
            var mockHttpClient = new Mock<HttpClient>();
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

            mockHttpClient.Setup(client => client.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(mockResponse);

            var cpuUsageService = new CpuUsageService(mockHttpClient.Object);

            var result = await cpuUsageService.GetCpuUsageAsync();

            Assert.NotNull(result);
            Assert.Equal(cpuUsage.UsagePercentage, result?.UsagePercentage);
            Assert.Equal(cpuUsage.Cores, result?.Cores);
            Assert.Equal(cpuUsage.Critical, result?.Critical);
        }

        [Fact]
        public async Task GetCpuUsageAsync_ShouldReturnNull_WhenUnsuccessful()
        {
            var mockHttpClient = new Mock<HttpClient>();
            var mockResponse = new HttpResponseMessage(HttpStatusCode.BadRequest);

            mockHttpClient.Setup(client => client.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(mockResponse);

            var cpuUsageService = new CpuUsageService(mockHttpClient.Object);

            var result = await cpuUsageService.GetCpuUsageAsync();

            Assert.Null(result);
        }
    }
}
