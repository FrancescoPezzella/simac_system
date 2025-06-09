using Xunit;
using Moq;
using BusinessLogicLayer.Services;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Domain;
using BusinessLogicLayer.Results;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimacProject.UnitTesting.ServicesTests
{
    public class RoleServiceTests
    {
        private readonly RoleService _roleService;
        private readonly Mock<IRoleRepository> _mockRoleRepository;
        private readonly Mock<ILogger<RoleService>> _mockLogger;

        public RoleServiceTests()
        {
            _mockRoleRepository = new Mock<IRoleRepository>();
            _mockLogger = new Mock<ILogger<RoleService>>();

            _roleService = new RoleService(_mockRoleRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAllRolesAsync_ShouldReturnSuccess_WhenRepositoryReturnsRoles()
        {
            // Arrange
            var roles = new List<RoleModel> { new RoleModel { Id = 1, Name = "Admin" } };

            _mockRoleRepository
                .Setup(repo => repo.GetAllRolesQueryAsync())
                .ReturnsAsync(roles);

            // Act
            var result = await _roleService.GetAllRolesAsync();

            // Assert
            Assert.True(result.Success);
            Assert.Equal(roles, result.AllRoles);
            Assert.Null(result.ErrorMessage);
        }

        [Fact]
        public async Task GetAllRolesAsync_ShouldLogErrorAndSetErrorMessage_WhenRepositoryThrowsException()
        {
            // Arrange
            var exception = new Exception("Database error");

            _mockRoleRepository
                .Setup(repo => repo.GetAllRolesQueryAsync())
                .ThrowsAsync(exception);

            // Act
            var result = await _roleService.GetAllRolesAsync();

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Failed to retrieve all roles.", result.ErrorMessage);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error retrieving all roles")),
                    exception,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllUsersWithRolesAsync_ShouldReturnUsersWithRoles()
        {
            // Arrange
            var usersWithRoles = new List<RoleManagerModel>
            {
                new RoleManagerModel
                {
                    Account = new AccountModel { Username = "user1" },
                    Role = new RoleModel { Name = "Admin" }
                }
            };

            _mockRoleRepository
                .Setup(repo => repo.GetAllUsersWithRolesQueryAsync())
                .ReturnsAsync(usersWithRoles);

            // Act
            var result = await _roleService.GetAllUsersWithRolesAsync();

            // Assert
            Assert.Equal(usersWithRoles, result);
        }

        [Theory]
        [InlineData("", 1, false, "Please enter a username.")]
        [InlineData("user", 0, false, "Please select a valid role.")]
        public async Task AssignRoleToUserAsync_ShouldReturnValidationError_WhenInputInvalid(string username, int roleId, bool expectedSuccess, string expectedMessage)
        {
            // Act
            var result = await _roleService.AssignRoleToUserAsync(username, roleId);

            // Assert
            Assert.Equal(expectedSuccess, result.Success);
            Assert.Equal(expectedMessage, result.Message);
        }

        [Fact]
        public async Task AssignRoleToUserAsync_ShouldReturnQueryError_WhenRepositoryReturnsError()
        {
            // Arrange
            var username = "user";
            var roleId = 1;
            var queryError = "Some DB error";

            _mockRoleRepository
                .Setup(repo => repo.AssignRoleToUserQueryAsync(username, roleId, 1))
                .ReturnsAsync(queryError);

            // Act
            var result = await _roleService.AssignRoleToUserAsync(username, roleId);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(queryError, result.Message);
        }

        [Fact]
        public async Task AssignRoleToUserAsync_ShouldReturnSuccess_WhenRepositoryReturnsNoError()
        {
            // Arrange
            var username = "user";
            var roleId = 1;

            _mockRoleRepository
                .Setup(repo => repo.AssignRoleToUserQueryAsync(username, roleId, 1))
                .ReturnsAsync((string)null);

            // Act
            var result = await _roleService.AssignRoleToUserAsync(username, roleId);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("You added a role. You a big boy now.", result.Message);
        }

        [Fact]
        public async Task RemoveRoleFromUserAsync_ShouldReturnQueryError_WhenRepositoryReturnsError()
        {
            // Arrange
            var username = "user";
            var projectId = 123;
            var queryError = "Some error";

            _mockRoleRepository
                .Setup(repo => repo.RemoveRoleFromUserQueryAsync(username, projectId))
                .ReturnsAsync(queryError);

            // Act
            var result = await _roleService.RemoveRoleFromUserAsync(username, projectId);

            // Assert
            Assert.Equal(queryError, result);
        }

        [Fact]
        public async Task RemoveRoleFromUserAsync_ShouldReturnNull_WhenRepositoryReturnsNoError()
        {
            // Arrange
            var username = "user";
            var projectId = 123;

            _mockRoleRepository
                .Setup(repo => repo.RemoveRoleFromUserQueryAsync(username, projectId))
                .ReturnsAsync((string)null);

            // Act
            var result = await _roleService.RemoveRoleFromUserAsync(username, projectId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateRoleAsync_ShouldReturnError_WhenRoleAlreadyExists()
        {
            // Arrange
            var role = new RoleModel { Name = "Admin" };

            _mockRoleRepository
                .Setup(repo => repo.DoesRoleExistAsync(role.Name))
                .ReturnsAsync(true);

            // Act
            var result = await _roleService.CreateRoleAsync(role);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Role with given name already exists.", result.ErrorMessage);
        }

        [Fact]
        public async Task CreateRoleAsync_ShouldReturnSuccess_WhenRoleCreated()
        {
            // Arrange
            var role = new RoleModel { Name = "Admin" };

            _mockRoleRepository
                .Setup(repo => repo.DoesRoleExistAsync(role.Name))
                .ReturnsAsync(false);

            _mockRoleRepository
                .Setup(repo => repo.CreateRoleAsync(role))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _roleService.CreateRoleAsync(role);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("A new role has been added to the universe!", result.SuccessMessage);
        }

        [Fact]
        public async Task CreateRoleAsync_ShouldLogErrorAndSetErrorMessage_WhenExceptionOccurs()
        {
            // Arrange
            var role = new RoleModel { Name = "Admin" };
            var exception = new Exception("DB error");

            _mockRoleRepository
                .Setup(repo => repo.DoesRoleExistAsync(role.Name))
                .ThrowsAsync(exception);

            // Act
            var result = await _roleService.CreateRoleAsync(role);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Failed to create a new role.", result.ErrorMessage);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error creating a new role")),
                    exception,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}
