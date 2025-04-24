using DataAccessLayer.Domain;

namespace BusinessLogicLayer.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleManagerModel>> GetAllUsersWithRolesAsync();
        Task<string> AssignRoleToUserAsync(string username, int roleId);
        Task<string> RemoveRoleFromUserAsync(string username, int projectId);
    }
}
