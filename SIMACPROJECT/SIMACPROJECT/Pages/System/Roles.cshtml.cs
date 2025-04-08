using BusinessLogicLayer.ViewModels.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    [Authorize] // User must be logged in!
    public class RolesModel : PageModel
    {
        private readonly MyDbContext _dbContext;

        private AppRoleManagerDTO AppRoleManagerDTO { get; set; } = new AppRoleManagerDTO();
        public List<AppRoleManagerDTO> AllUsersWithRoles { get; set; } = new List<AppRoleManagerDTO>();

        public RolesModel(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void OnGet()
        {
            try
            {
                AllUsersWithRoles = _dbContext.AppRoleManager
                    .Select(g => new AppRoleManagerDTO
                    {
                        User_Id = g.User_Id,
                        Username = g.AppUser.Username,
                        Role_Id = g.Role_Id,
                        RoleName = g.AppRole.Name,
                        Project_Id = g.Project_Id,
                        ProjectName = "Default Project" // Change later if we have more projects
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error (Are you connected to a Database?): {ex}");
            }
        }

        public IActionResult OnPost(string username, int roleId)
        {
            if (roleId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a valid role");
                return Page();
            }

            // Find the user by the entered username
            var user = _dbContext.AppUser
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
                    var existingRole = _dbContext.AppRoleManager
                        .FirstOrDefault(u => u.User_Id == user.Id && u.Project_Id == 1);

                    if (existingRole == null)
                    {
                        var newRoleToUser = new AppRoleManagerModel
                        {
                            User_Id = user.Id,
                            Role_Id = roleId,
                            Project_Id = 1 // Default project ID
                        };

                        _dbContext.AppRoleManager.Add(newRoleToUser);
                    }
                    else
                    {
                        existingRole.Role_Id = roleId;
                        _dbContext.AppRoleManager.Update(existingRole);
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
            var user = _dbContext.AppUser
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
                    var roleAssignment = _dbContext.AppRoleManager
                        .FirstOrDefault(ar => ar.User_Id == user.Id && ar.Project_Id == projectId);

                    if (roleAssignment != null)
                    {
                        _dbContext.AppRoleManager.Remove(roleAssignment);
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
