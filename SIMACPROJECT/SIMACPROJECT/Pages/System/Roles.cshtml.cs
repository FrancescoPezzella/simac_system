using BusinessLogicLayer.Interfaces;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    [Authorize]
    public class RolesModel : PageModel
    {

        private readonly IRoleService _roleService;
        public List<RoleManagerModel> AllUsersWithRoles { get; set; }

        public RolesModel(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task OnGet()
        {
            try
            {
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error (Are you connected to a Database?): {ex}";
            }
        }

        public async Task<IActionResult> OnPost(string username, int roleId)
        {
            var error = await _roleService.AssignRoleToUserAsync(username, roleId);

            if (error != null)
            {
                TempData["Error"] = error.ToString();
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }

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
