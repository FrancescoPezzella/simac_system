using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessLogicLayer.Services.EmailServices;
using Microsoft.Extensions.Configuration;

//not sure yet how to test this

namespace UnitTesting
{
    public class DatabaseServiceTests
    {
        [Fact]
        public async Task GetAllUserEmailsAsync_ReturnsEmails()
        {
            var mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(c => c.GetConnectionString("MyDbContext"))
                .Returns("your_connection_string_here");

            var dbService = new DatabaseService(mockConfiguration.Object);

            // Act
            var emails = await dbService.GetAllUserEmailsAsync();

            Assert.NotEmpty(emails);
        }
    }
}