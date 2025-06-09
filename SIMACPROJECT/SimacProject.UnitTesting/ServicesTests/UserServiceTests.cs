using Xunit;
using Moq;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Repositories;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Domain;
using System.Threading.Tasks;

namespace SimacProject.UnitTesting.ServicesTests
{
    public class UserServiceTests
    {
        private readonly UserService _userService;
        private readonly Mock<IUserRepository> _mockUserRepository;

        public UserServiceTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _userService = new UserService(_mockUserRepository.Object);
        }

        [Fact]
        public async Task GetUserProfileAsync_ShouldReturnUserProfile_WhenUserExists()
        {
            // Arrange
            var username = "testuser";
            var user = new AccountModel
            {
                Username = username,
                Email = "test@example.com",
                PhoneNumber = "123456789",
                Password = "hashedpassword",
                PushNotifications = true,
                EmailNotifications = true,
                SMSNotifications = false,
                TwoFactorAuthentification = true
            };

            _mockUserRepository
                .Setup(repo => repo.GetUserByUsernameAsync(username))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.GetUserProfileAsync(username);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Username, result.Username);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.PhoneNumber, result.PhoneNumber);
            Assert.Equal(user.Password, result.Password);
            Assert.True(result.PushNotifications);
            Assert.True(result.EmailNotifications);
            Assert.False(result.SMSNotifications);
            Assert.True(result.TwoFactorAuthentification);
        }

        [Fact]
        public async Task UpdateUserProfileAsync_ShouldReturnUserNotFound_WhenUserDoesNotExist()
        {
            // Arrange
            var dto = new UserProfileDTO { Username = "nonexistentuser" };

            _mockUserRepository
                .Setup(repo => repo.GetUserByUsernameAsync(dto.Username))
                .ReturnsAsync((AccountModel)null);

            // Act
            var result = await _userService.UpdateUserProfileAsync(dto);

            // Assert
            Assert.Equal("User not found", result);
        }

        [Fact]
        public async Task GetRoleFromUsernameAsync_ShouldReturnCorrectRole()
        {
            // Arrange
            var username = "testuser";
            var expectedRole = "Admin";

            _mockUserRepository
                .Setup(repo => repo.GetRoleByUsername(username))
                .ReturnsAsync(expectedRole);

            // Act
            var result = await _userService.GetRoleFromUsernameAsync(username);

            // Assert
            Assert.Equal(expectedRole, result);
        }

        [Fact]
        public async Task DeleteAccountAsync_ShouldCallRepositoryDelete()
        {
            // Arrange
            var username = "testuser";

            _mockUserRepository
                .Setup(repo => repo.DeleteUserByUsernameAsync(username))
                .Returns(Task.CompletedTask)
                .Verifiable();

            // Act
            await _userService.DeleteAccountAsync(username);

            // Assert
            _mockUserRepository.Verify(repo => repo.DeleteUserByUsernameAsync(username), Times.Once);
        }

        [Fact]
        public async Task TwoFactorIsEnabled_ShouldReturnCorrectValue()
        {
            // Arrange
            var username = "testuser";
            bool? enabled = true;

            _mockUserRepository
                .Setup(repo => repo.TwoFactorIsEnabled(username))
                .ReturnsAsync(enabled);

            // Act
            var result = await _userService.TwoFactorIsEnabled(username);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task SystemRefreshSpeed_ShouldReturnCorrectValue()
        {
            // Arrange
            var username = "testuser";
            var refreshSpeed = 5000;

            _mockUserRepository
                .Setup(repo => repo.SystemRefreshSpeed(username))
                .ReturnsAsync(refreshSpeed);

            // Act
            var result = await _userService.SystemRefreshSpeed(username);

            // Assert
            Assert.Equal(refreshSpeed, result);
        }

        [Fact]
        public async Task AddTwoFactorCode_ShouldCallAddWithGeneratedCode()
        {
            // Arrange
            var username = "testuser";
            string? capturedCode = null;

            _mockUserRepository
                .Setup(repo => repo.AddTwoFactorCode(username, It.IsAny<string>()))
                .Callback<string, string>((_, code) => capturedCode = code)
                .Returns(Task.CompletedTask);

            // Act
            await _userService.AddTwoFactorCode(username);

            // Assert
            Assert.NotNull(capturedCode);
            Assert.Equal(6, capturedCode.Length);
        }

        [Fact]
        public async Task GetTwoFactorCode_ShouldReturnCode()
        {
            // Arrange
            var username = "testuser";
            var expectedCode = "ABC123";

            _mockUserRepository
                .Setup(repo => repo.AddTwoFactorCode(username, It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            _mockUserRepository
                .Setup(repo => repo.GetTwoFactorCode(username))
                .ReturnsAsync(expectedCode);

            // Act
            var result = await _userService.GetTwoFactorCode(username);

            // Assert
            Assert.Equal(expectedCode, result);
        }

        [Fact]
        public async Task RemoveTwoFactorCode_ShouldCallRepository()
        {
            // Arrange
            var username = "testuser";

            _mockUserRepository
                .Setup(repo => repo.RemoveTwoFactorCode(username))
                .Returns(Task.CompletedTask)
                .Verifiable();

            // Act
            await _userService.RemoveTwoFactorCode(username);

            // Assert
            _mockUserRepository.Verify(repo => repo.RemoveTwoFactorCode(username), Times.Once);
        }
    }
}
