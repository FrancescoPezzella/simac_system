using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.WebSystem
{
    [Authorize]
    public class RolesModel : PageModel
    {
        private readonly UserService _userService;
        public string role { get; private set; }

        public List<RoleModel> AvailableRoles { get; private set; }

        private readonly RoleService _roleService;
        private readonly IStringLocalizer<RolesModel> _localizer;
        public List<RoleManagerModel> AllUsersWithRoles { get; set; }

        public string PageTitle;
        public string Header;
        public string SelectRole;
        public string Admin;
        public string SimacAdmin;
        public string Dev;
        public string Reporter;
        public string AddUser;
        public string UserText;
        public string Project;
        public string Role;
        public string UserTable;
        public string ProjectTable;
        public string RoleTable;
        public string ChangeRole;
        public string RemoveUser;

        public RolesModel(UserService userService, RoleService roleService, IStringLocalizer<RolesModel> localizer)
        {
            _userService = userService;
            _roleService = roleService;
            _localizer = localizer;
        }

        public async Task<IActionResult> OnGet()
        {
            PageTitle = _localizer["PageTitle"];
            Header = _localizer["Header"];
            SelectRole = _localizer["SelectRole"];
            Admin = _localizer["Admin"];
            SimacAdmin = _localizer["SimacAdmin"];
            Dev = _localizer["Dev"];
            Reporter = _localizer["Reporter"];
            AddUser = _localizer["AddUser"];
            UserText = _localizer["UserText"];
            Project = _localizer["Project"];
            Role = _localizer["Role"];
            UserTable = _localizer["UserTable"];
            ProjectTable = _localizer["ProjectTable"];
            RoleTable = _localizer["RoleTable"];
            ChangeRole = _localizer["ChangeRole"];
            RemoveUser = _localizer["RemoveUser"];

            try
            {
                var result = await _roleService.GetAllRolesAsync();

                if (!result.Success)
                {
                    TempData["Success"] = result.ErrorMessage;
                }

                AvailableRoles = result.AllRoles;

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
            var (success, result) = await _roleService.AssignRoleToUserAsync(username, roleId);

            if (success == false)
            {
                TempData["Error"] = result.ToString();
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }
            else
            {
                TempData["Success"] = result.ToString();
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
