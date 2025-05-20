using DataAccessLayer.Domain;

namespace BusinessLogicLayer.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleManagerModel>> GetAllUsersWithRolesAsync();
        Task<(bool Success, string Message)> AssignRoleToUserAsync(string username, int roleId);
        Task<string> RemoveRoleFromUserAsync(string username, int projectId);
    }
}
