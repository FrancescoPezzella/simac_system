using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLogicLayer.Services;

namespace SIMACPROJECT.Pages.System
{
    [Authorize] // User must be logged in!
    public class RolesModel : PageModel
    {
        private readonly MyDbContext _dbContext;
        private readonly UserService _userService;
        public string role { get; private set; }

        private RoleManagerDTO AppRoleManagerDTO { get; set; } = new RoleManagerDTO();
        public List<RoleManagerDTO> AllUsersWithRoles { get; set; } = new List<RoleManagerDTO>();

        public RolesModel(MyDbContext dbContext, UserService userService)
        {
            _dbContext = dbContext;
            _userService = userService;
        }

        public async Task<IActionResult> OnGet()
        {
            try
            {
                AllUsersWithRoles = _dbContext.RoleManager
                    .Select(g => new RoleManagerDTO
                    {
                        User_Id = g.User_Id,
                        Username = g.Account.Username,
                        Role_Id = g.Role_Id,
                        RoleName = g.Role.Name,
                        Project_Id = g.Project_Id,
                        ProjectName = "Default Project" // Change later if we have more projects
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error (Are you connected to a Database?): {ex}");
            }

            var username = User.Identity?.Name;

            role = await _userService.GetRoleFromUsernameAsync(username);
            
            if (role == "Administrator" || role == "SimacAdministrator")
            {
                return Page();
            }

            return RedirectToPage("/Index");

        }

        public IActionResult OnPost(string username, int roleId)
        {
            if (roleId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a valid role");
                return Page();
            }

            // Find the user by the entered username
            var user = _dbContext.Account
                .Where(u => u.Username == username)
                .Select(u => new { u.Id, u.Username })
                .FirstOrDefault();

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, $"User '{username}' not found.");
                return Page();
            }

            using (var transaction = _dbContext.Database.BeginTransaction())
            {
                try
                {
                    var existingRole = _dbContext.RoleManager
                        .FirstOrDefault(u => u.User_Id == user.Id && u.Project_Id == 1);

                    if (existingRole == null)
                    {
                        var newRoleToUser = new RoleManagerModel
                        {
                            User_Id = user.Id,
                            Role_Id = roleId,
                            Project_Id = 1 // Default project ID
                        };

                        _dbContext.RoleManager.Add(newRoleToUser);
                    }
                    else
                    {
                        existingRole.Role_Id = roleId;
                        _dbContext.RoleManager.Update(existingRole);
                    }

                    _dbContext.SaveChanges();
                    transaction.Commit();
                    return RedirectToPage("/System/Roles");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError(string.Empty, $"Transaction error: {ex}");
                }
            }

            return Page();
        }

        public IActionResult OnPostDeleteUser(string username, int projectId)
        {
            // Find the user in AppUser table
            var user = _dbContext.Account
                .FirstOrDefault(u => u.Username == username);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User not found");
                return Page();
            }

            using (var transaction = _dbContext.Database.BeginTransaction())
            {
                try
                {
                    // Find and remove the role assignment
                    var roleAssignment = _dbContext.RoleManager
                        .FirstOrDefault(ar => ar.User_Id == user.Id && ar.Project_Id == projectId);

                    if (roleAssignment != null)
                    {
                        _dbContext.RoleManager.Remove(roleAssignment);
                        _dbContext.SaveChanges();
                        transaction.Commit();
                        return RedirectToPage("/System/Roles");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Role assignment not found");
                        transaction.Rollback();
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError(string.Empty, $"Error removing user: {ex.Message}");
                }
            }

            return Page();
        }
    }
}
