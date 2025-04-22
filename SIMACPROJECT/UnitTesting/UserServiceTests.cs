using Moq;
using Xunit;
using DataAccessLayer.Repositories;
using DataAccessLayer.Domain;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Models.DTOs;
using System.Threading.Tasks;
using DataAccessLayer.Data;

namespace UnitTesting
{
    public class UserServiceTests
    {
        [Fact]
        public async Task GetUserProfileAsync_ShouldReturnUserProfile_WhenUserExists()
        {
            // Arrange
            var mockRepo = new Mock<UserRepository>(Mock.Of<MyDbContext>());
            var mockAccount = new AccountModel
            {
                Username = "testuser",
                Email = "test@example.com",
                PhoneNumber = "1234567890",
                Password = "password123",
                PushNotifications = true,
                EmailNotifications = false,
                SMSNotifications = true
            };

            // Mock the GetUserByUsernameAsync method to return the mock AccountModel
            mockRepo.Setup(repo => repo.GetUserByUsernameAsync("testuser"))
                    .ReturnsAsync(mockAccount);

            var userService = new UserService(mockRepo.Object);

            // Act
            var result = await userService.GetUserProfileAsync("testuser");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("testuser", result?.Username);
            Assert.Equal("test@example.com", result?.Email);
            Assert.Equal("1234567890", result?.PhoneNumber);
            Assert.Equal("password123", result?.Password);
            Assert.True(result?.PushNotifications);
        }

        [Fact]
        public async Task GetUserProfileAsync_ShouldReturnNull_WhenUserDoesNotExist()
        {
            // Arrange
            var mockRepo = new Mock<UserRepository>(Mock.Of<MyDbContext>());

            // Mock the GetUserByUsernameAsync method to return null
            mockRepo.Setup(repo => repo.GetUserByUsernameAsync("nonexistentuser"))
                    .ReturnsAsync((AccountModel?)null);

            var userService = new UserService(mockRepo.Object);

            // Act
            var result = await userService.GetUserProfileAsync("nonexistentuser");

            // Assert
            Assert.Null(result);
        }
    }
}
