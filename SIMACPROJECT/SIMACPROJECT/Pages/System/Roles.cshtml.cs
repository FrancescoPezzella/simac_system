using DataLogicLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMACPROJECT.ModelsHere.ViewModels;

namespace SIMACPROJECT.Pages.System
{
    public class RolesModel : PageModel
    {
        private readonly MyDbContext _dbContext;

        public List<AddUserToRoleList> UsersInList { get; set; } = new List<AddUserToRoleList>();

        public RolesModel(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void OnGet()
        {
            try
            {
                UsersInList = _dbContext.AppUser
                    .Select(g => new AddUserToRoleList
                    {
                        Username = g.Username,
                        UserRole = "Admin", // This is a placeholder
                        LastLogin = g.LastLogin
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex}");
            }

            //using (var transaction = _dbContext.Database.BeginTransaction())
            //{
            //    try
            //    {
            //        var


            //        transaction.Commit();
            //    }
            //    catch (Exception ex)
            //    {
            //        transaction.Rollback();
            //        ModelState.AddModelError(string.Empty, $"Transaction error: {ex}");
            //    }
            //}
        }

        public IActionResult OnPost()
        {
            // Add functionality later

            return Page();
        }
    }
}
