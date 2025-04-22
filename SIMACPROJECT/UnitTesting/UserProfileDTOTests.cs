using Xunit;
using BusinessLogicLayer.Models.DTOs;

namespace UnitTesting
{
    public class UserProfileDTOTests
    {
        [Fact]
        public void UserProfileDTO_ShouldInitializeProperties()
        {
            var userProfile = new UserProfileDTO
            {
                Username = "testuser",
                Email = "test@example.com",
                PhoneNumber = "1234567890",
                Password = "password123",
                PushNotifications = true,
                EmailNotifications = false,
                SMSNotifications = true
            };

            Assert.Equal("testuser", userProfile.Username);
            Assert.Equal("test@example.com", userProfile.Email);
            Assert.Equal("1234567890", userProfile.PhoneNumber);
            Assert.Equal("password123", userProfile.Password);
            Assert.True(userProfile.PushNotifications);
            Assert.False(userProfile.EmailNotifications);
            Assert.True(userProfile.SMSNotifications);
        }
    }
}
