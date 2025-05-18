using BusinessLogicLayer.Interfaces;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<List<RoleManagerModel>> GetAllUsersWithRolesAsync()
        {
            return await _roleRepository.GetAllUsersWithRolesQueryAsync();
        }

        public async Task<(bool Success, string Message)> AssignRoleToUserAsync(string username, int roleId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                    return (false, "Please enter a username.");

                if (roleId <= 0)
                    return (false, "Please select a valid role.");

                string queryError = await _roleRepository.AssignRoleToUserQueryAsync(username, roleId);

                if (queryError != null)
                    return (false, queryError);

                return (true, "You added a role. You a big boy now.");
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");

            }
        }

        public async Task<string> RemoveRoleFromUserAsync(string username, int projectId)
        {
            try
            {
                string queryError = await _roleRepository.RemoveRoleFromUserQueryAsync(username, projectId);

                if (queryError != null)
                    return queryError;

                return null; // Success
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";

            }
        }
    }
}