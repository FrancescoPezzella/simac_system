using DataAccessLayer.Domain;

namespace DataAccessLayer.Interfaces
{
    public interface IRoleRepository
    {
        Task<bool> DoesRoleExistAsync(string role);
        Task<List<RoleModel>> GetAllRolesQueryAsync();
        Task<List<RoleManagerModel>> GetAllUsersWithRolesQueryAsync();
        Task<RoleModel> GetRolePermissions(string role);
        Task<string> AssignRoleToUserQueryAsync(string username, int roleId, int projectId = 1);
        Task<string> RemoveRoleFromUserQueryAsync(string username, int projectId = 1);
        Task CreateRoleAsync(RoleModel roleDTO);
    }
}
