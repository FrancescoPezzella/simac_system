using BusinessLogicLayer.Services.EmailServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

//not sure yet how to test this
namespace UnitTesting
{
    public class EmailServiceTests
    {
        [Fact]
        public async Task SendEmailAsync_ReturnsFalse_OnInvalidEmail()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json") // or add values directly if needed
                .Build();

            var emailService = new EmailService(config);

            // Act
            var result = await emailService.SendEmailAsync("invalid-email", "Test", "Body");

            // Assert
            Assert.False(result); // Should fail with an invalid email format
        }
    }

}
