using BusinessLogicLayer.Results;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Services
{
    public class PagePermissionService
    {
        private readonly UserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ILogger<RoleService> _logger;

        public PagePermissionService(
            UserRepository userRepository, IRoleRepository roleRepository, ILogger<RoleService> logger)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _logger = logger;
        }

        public async Task<LayoutResult> GetUserRoleAsync(string username)
        {
            var result = new LayoutResult();

            try
            {
                var roleName = await _userRepository.GetRoleByUsername(username);

                if (String.IsNullOrEmpty(roleName))
                {
                    return result;
                }

                result.RoleName = roleName;
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role for user: {Username}", username);
                result.ErrorMessage = "An error occurred while retrieving role.";
            }

            return result;
        }

        public async Task<PermissionsResult> GetRolePermissionsAsync(string username)
        {
            var result = new PermissionsResult();

            try
            {
                var roleName = await _userRepository.GetRoleByUsername(username);

                var role = await _roleRepository.GetRolePermissions(roleName);

                result.RolePermissions = role;

                result.HasStatusPageAccess = role.StatusPageAccess;
                result.HasRolesPageAccess = role.RolesPageAccess;
                result.HasHistoryPageAccess = role.HistoryPageAccess;
                result.HasAnalyticsPageAccess = role.AnalyticsPageAccess;
                result.HasNotificationsPageAccess = role.NotificationsPageAccess;
                result.CanEditRoles = role.EditRoles;
                result.CanSendEmails = role.SendEmails;

                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role permissions for user: {Username}", username);
                result.ErrorMessage = "An error occurred while retrieving role permissions.";
            }

            return result;
        }
    }
}
