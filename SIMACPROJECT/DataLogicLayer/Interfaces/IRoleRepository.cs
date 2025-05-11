using DataAccessLayer.Domain;

namespace DataAccessLayer.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<RoleManagerModel>> GetAllUsersWithRolesQueryAsync();
        Task<string> AssignRoleToUserQueryAsync(string username, int roleId, int projectId = 1);
        Task<string> RemoveRoleFromUserQueryAsync(string username, int projectId = 1);
        Task<List<string>> GetUserRolesAsync(string username);
        Task<bool> IsUserInRoleAsync(string username, string roleName);
    }
}
