using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessLogicLayer.Services.EmailServices; // Adjust namespace

namespace UnitTesting
{
    public class DatabaseServiceTests
    {
        [Fact]
        public async Task GetAllUserEmailsAsync_ReturnsMockedEmails()
        {
            // Arrange
            var mockDatabaseService = new Mock<IDatabaseService>();

            var fakeEmails = new List<string> { "user1@example.com", "user2@example.com" };

            mockDatabaseService.Setup(service => service.GetAllUserEmailsAsync())
                                .ReturnsAsync(fakeEmails);

            // Act
            var emails = await mockDatabaseService.Object.GetAllUserEmailsAsync();

            // Assert
            Assert.NotNull(emails);
            Assert.Equal(2, emails.Count);
            Assert.Contains("user1@example.com", emails);
            Assert.Contains("user2@example.com", emails);
        }
    }
}
