using Xunit;
using Microsoft.Extensions.Configuration;
using BusinessLogicLayer.Services.EmailServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UnitTesting
{
    public class EmailServiceTests
    {
        [Fact]
        public async Task SendEmailAsync_ReturnsFalse_OnInvalidEmail()
        {
            // Arrange
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Smtp:Host", "smtp.example.com"},
                {"Smtp:Port", "587"},
                {"Smtp:Username", "test@example.com"},
                {"Smtp:Password", "password123"},
                {"Smtp:EnableSSL", "true"}
            };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            var emailService = new EmailService(config);

            // Act
            var result = await emailService.SendEmailAsync("invalid-email", "Test", "Body");

            // Assert
            Assert.False(result); // Should fail because the email is invalid
        }
    }
}
