using BusinessLogicLayer.Models.DTOs;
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

        private RoleManagerDTO AppRoleManagerDTO { get; set; } = new RoleManagerDTO();
        public List<RoleManagerDTO> AllUsersWithRoles { get; set; } = new List<RoleManagerDTO>();

        public RolesModel(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private List<RoleManagerDTO> LoadUsersWithRoles()
        {
            return _dbContext.RoleManager
                .Select(g => new RoleManagerDTO
                {
                    User_Id = g.User_Id,
                    Username = g.Account.Username,
                    Role_Id = g.Role_Id,
                    RoleName = g.Role.Name,
                    Project_Id = g.Project_Id,
                    ProjectName = "Default Project"
                })
                .ToList();
        }

        public void OnGet()
        {
            try
            {
                AllUsersWithRoles = LoadUsersWithRoles();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error (Are you connected to a Database?): {ex}";
            }
        }

        public IActionResult OnPost(string username, int roleId)
        {
            if (roleId <= 0)
            {
                TempData["Error"] = "Please select a valid role";
                AllUsersWithRoles = LoadUsersWithRoles();
                return RedirectToPage();
            }

            // Find the user by the entered username
            var user = _dbContext.Account
                .Where(u => u.Username == username)
                .Select(u => new { u.Id, u.Username })
                .FirstOrDefault();

            if (user == null)
            {
                TempData["Error"] = $"User '{username}' not found.";
                AllUsersWithRoles = LoadUsersWithRoles();
                return RedirectToPage();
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
                    return RedirectToPage();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = $"Transaction error: {ex}";
                    AllUsersWithRoles = LoadUsersWithRoles();
                    return RedirectToPage();
                }
            }
        }

        public IActionResult OnPostDeleteUser(string username, int projectId)
        {
            // Find the user in AppUser table
            var user = _dbContext.Account
                .FirstOrDefault(u => u.Username == username);

            if (user == null)
            {
                TempData["Error"] = $"User '{username}' not found.";
                AllUsersWithRoles = LoadUsersWithRoles();
                return RedirectToPage();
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
                    }
                    else
                    {
                        TempData["Error"] = "Role assignment not found";
                        transaction.Rollback();
                    }
                    return RedirectToPage();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = $"Error removing user: {ex.Message}";
                    AllUsersWithRoles = LoadUsersWithRoles();
                    return RedirectToPage();
                }
            }
        }
    }
}
