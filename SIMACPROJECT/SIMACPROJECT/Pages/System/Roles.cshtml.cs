using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMACPROJECT.Data;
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
                ModelState.AddModelError(string.Empty, "The data won't load if you're not connected to the database!");
            }
        }

        public IActionResult OnPost()
        {
            // Add functionality later

            return Page();
        }
    }
}
