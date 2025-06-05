using BusinessLogicLayer.Results;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Services
{
    public class RoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly ILogger<RoleService> _logger;

        public RoleService(IRoleRepository roleRepository, ILogger<RoleService> logger)
        {
            _roleRepository = roleRepository;
            _logger = logger;
        }

        public async Task<RolesResult> GetAllRolesAsync()
        {
            var result = new RolesResult();

            try
            {
                result.AllRoles = await _roleRepository.GetAllRolesQueryAsync();

                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all roles from Database");
                result.ErrorMessage = "Failed to retrieve all roles.";
            }

            return result;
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

        public async Task<DefaultResult> CreateRoleAsync(RoleModel roleDTO)
        {
            var result = new DefaultResult();

            try
            {
                bool roleExists = await _roleRepository.DoesRoleExistAsync(roleDTO.Name);

                if (roleExists)
                {
                    result.ErrorMessage = "Role with given name already exists.";
                    return result;
                }

                await _roleRepository.CreateRoleAsync(roleDTO);

                result.Success = true;
                result.SuccessMessage = "A new role has been added to the universe!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating a new role");
                result.ErrorMessage = "Failed to create a new role.";
            }

            return result;
        }
    }
}