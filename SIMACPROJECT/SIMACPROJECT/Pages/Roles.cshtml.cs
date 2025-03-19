using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class RolesModel : PageModel
    {
        private readonly UserManager userManager;

        public RolesModel(UserManager _userManager)
        {
            this.userManager = _userManager;
        }

        public void OnGet()
        {
        }
        
        public IActionResult OnPost()
        {
            // Check if the user is in the database
            var existingUser = UserManager.User()
                .FirstOrDefault(u => u.Username == AddNewUserRequest.Username);

            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "This user does not exist.");
                return Page(); 
            }
        }
    }
}
