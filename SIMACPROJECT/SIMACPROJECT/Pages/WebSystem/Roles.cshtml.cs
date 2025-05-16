using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.WebSystem
{
    [Authorize]
    public class RolesModel : PageModel
    {
        private readonly UserService _userService;
        public string role { get; private set; }

        private readonly IRoleService _roleService;
        public List<RoleManagerModel> AllUsersWithRoles { get; set; }

        public RolesModel(UserService userService, IRoleService roleService)
        {
            _userService = userService;
            _roleService = roleService;
        }

        public async Task<IActionResult> OnGet()
        {
            try
            {
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error (Are you connected to a Database?): {ex}";
            }

            var username = User.Identity?.Name;

            role = await _userService.GetRoleFromUsernameAsync(username);

            if (role == "Administrator" || role == "SimacAdministrator")
            {
                return Page();
            }

            return RedirectToPage("/Index");

        }

        public async Task<IActionResult> OnPost(string username, int roleId)
        {
            if (username != User.Identity?.Name)
            {
                var error = await _roleService.AssignRoleToUserAsync(username, roleId);

                if (error != null)
                {
                    TempData["Error"] = error.ToString();
                    AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
                }
                else
                {
                    TempData["Success"] = "Congrats. You added a role. You a big boy now, huh.";
                }
                return RedirectToPage();
            }

            TempData["Error"] = "You cannot change your own role.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUser(string username, int projectId)
        {
            var error = await _roleService.RemoveRoleFromUserAsync(username, projectId);

            if (error != null)
            {
                TempData["Error"] = error.ToString();
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }

            return RedirectToPage();
        }
    }
}
