using Xunit;
using Moq;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Models;
using DataAccessLayer.Interfaces;
using System;
using System.Threading.Tasks;

namespace SimacProject.UnitTesting.ServicesTests
{
    public class SignUpServiceTests
    {
        private readonly SignUpService _signUpService;
        private readonly Mock<ISignUpRepository> _mockSignUpRepository;

        public SignUpServiceTests()
        {
            _mockSignUpRepository = new Mock<ISignUpRepository>();
            _signUpService = new SignUpService(_mockSignUpRepository.Object);
        }

        [Fact]
        public async Task CreateAccountAsync_ShouldReturnUsernameExistsMessage_WhenUsernameAlreadyExists()
        {
            // Arrange
            var userRequest = new AddAccount { Username = "testuser", Email = "test@example.com", PhoneNumber = "123456", Password = "password" };

            _mockSignUpRepository
                .Setup(repo => repo.UsernameExistsAsync(userRequest.Username))
                .ReturnsAsync(true);

            // Act
            var result = await _signUpService.CreateAccountAsync(userRequest);

            // Assert
            Assert.Equal("This username already exists.", result);
        }

        [Fact]
        public async Task CreateAccountAsync_ShouldReturnEmailExistsMessage_WhenEmailAlreadyExists()
        {
            // Arrange
            var userRequest = new AddAccount { Username = "testuser", Email = "test@example.com", PhoneNumber = "123456", Password = "password" };

            _mockSignUpRepository
                .Setup(repo => repo.UsernameExistsAsync(userRequest.Username))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.EmailExistsAsync(userRequest.Email))
                .ReturnsAsync(true);

            // Act
            var result = await _signUpService.CreateAccountAsync(userRequest);

            // Assert
            Assert.Equal("This email is already in use.", result);
        }

        [Fact]
        public async Task CreateAccountAsync_ShouldReturnPhoneNumberExistsMessage_WhenPhoneNumberAlreadyExists()
        {
            // Arrange
            var userRequest = new AddAccount { Username = "testuser", Email = "test@example.com", PhoneNumber = "123456", Password = "password" };

            _mockSignUpRepository
                .Setup(repo => repo.UsernameExistsAsync(userRequest.Username))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.EmailExistsAsync(userRequest.Email))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.PhoneNumberExistsAsync(userRequest.PhoneNumber))
                .ReturnsAsync(true);

            // Act
            var result = await _signUpService.CreateAccountAsync(userRequest);

            // Assert
            Assert.Equal("This phone number is already in use.", result);
        }

        [Fact]
        public async Task CreateAccountAsync_ShouldReturnNull_WhenAccountCreatedSuccessfully()
        {
            // Arrange
            var userRequest = new AddAccount { Username = "testuser", Email = "test@example.com", PhoneNumber = "123456", Password = "password" };

            _mockSignUpRepository
                .Setup(repo => repo.UsernameExistsAsync(userRequest.Username))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.EmailExistsAsync(userRequest.Email))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.PhoneNumberExistsAsync(userRequest.PhoneNumber))
                .ReturnsAsync(false);

            _mockSignUpRepository
                .Setup(repo => repo.CreateUserAsync(
                    userRequest.Username,
                    userRequest.Email,
                    It.IsAny<string>(), // Password is hashed, so we match any string here
                    userRequest.PhoneNumber))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _signUpService.CreateAccountAsync(userRequest);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAccountAsync_ShouldReturnErrorMessage_WhenExceptionIsThrown()
        {
            // Arrange
            var userRequest = new AddAccount { Username = "testuser", Email = "test@example.com", PhoneNumber = "123456", Password = "password" };

            _mockSignUpRepository
                .Setup(repo => repo.UsernameExistsAsync(userRequest.Username))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _signUpService.CreateAccountAsync(userRequest);

            // Assert
            Assert.Contains("An error occurred", result);
        }
    }
}
