using Xunit;
using BusinessLogicLayer.Models.DTOs;

namespace UnitTesting
{
    public class RoleManagerDTOTests
    {
        [Fact]
        public void RoleManagerDTO_ShouldInitializeProperties()
        {
            var roleManager = new RoleManagerDTO
            {
                User_Id = 1,
                Username = "testuser",
                Role_Id = 2,
                RoleName = "Admin",
                Project_Id = 101,
                ProjectName = "Test Project"
            };

            Assert.Equal(1, roleManager.User_Id);
            Assert.Equal("testuser", roleManager.Username);
            Assert.Equal(2, roleManager.Role_Id);
            Assert.Equal("Admin", roleManager.RoleName);
            Assert.Equal(101, roleManager.Project_Id);
            Assert.Equal("Test Project", roleManager.ProjectName);
        }
    }
}
