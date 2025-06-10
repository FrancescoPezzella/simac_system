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
        private readonly RoleService _roleService;
        private PagePermissionService _permissionService;
        private readonly IStringLocalizer<RolesModel> _localizer;

        [BindProperty(SupportsGet = true)] public string? Tab { get; set; } = "ManageRoles";

        [BindProperty]
        public RoleModel RoleDTO { get; set; }


        public List<RoleModel> AvailableRoles { get; private set; }
        public bool CanEditRoles { get; private set; }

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

        public RolesModel(RoleService roleService,
            PagePermissionService permissionService,
            IStringLocalizer<RolesModel> localizer)
        {
            _roleService = roleService;
            _permissionService = permissionService;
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

            // Retrieve all ROLES from DB instead of hardcoded values
            var result = await _roleService.GetAllRolesAsync();

            if (!result.Success)
            {
                TempData["Success"] = result.ErrorMessage;
            }

            AvailableRoles = result.AllRoles;

            // Role settings are now ALL set in DB and no longer hardcoded into FrontEnd
            // This can now be scaled
            var username = User.Identity?.Name;

            var resultTwo = await _permissionService.GetRolePermissionsAsync(username);

            if (!resultTwo.HasRolesPageAccess)
            {
                return RedirectToPage("/Index");
            }

            CanEditRoles = resultTwo.CanEditRoles;

            // Old code
            try
            {
                AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error (Are you connected to a Database?): {ex}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAssignRole(string username, int roleId)
        {
            var (success, result) = await _roleService.AssignRoleToUserAsync(username, roleId);

            if (success == false)
            {
                TempData["Error"] = result.ToString();
            }
            else
            {
                TempData["Success"] = result.ToString();
            }

            // These are important to update all data without errors
            AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            await OnGet();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateRole()
        {
            var newRoleRequest = new RoleModel
            {
                Name = RoleDTO.Name,
                Description = RoleDTO.Description,
                StatusPageAccess = RoleDTO.StatusPageAccess,
                RolesPageAccess = RoleDTO.RolesPageAccess,
                HistoryPageAccess = RoleDTO.HistoryPageAccess,
                AnalyticsPageAccess = RoleDTO.AnalyticsPageAccess,
                NotificationsPageAccess = RoleDTO.NotificationsPageAccess,
                EditRoles = RoleDTO.EditRoles,
                SendEmails = RoleDTO.SendEmails
            };

            var result = await _roleService.CreateRoleAsync(newRoleRequest);

            if (!result.Success)
            {
                TempData["Error"] = result.ErrorMessage;
            }
            else
            {
                TempData["Success"] = result.SuccessMessage;
            }

            // These are important to update all data without errors
            AllUsersWithRoles = await _roleService.GetAllUsersWithRolesAsync();
            await OnGet();

            Tab = "StayOnTheSameGodDamnPage";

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
