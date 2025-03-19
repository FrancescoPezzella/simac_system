using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class RolesModel : PageModel
    {

        public void OnGet()
        {
        }
        
        public IActionResult OnPost()
        {
            // Check if the user is in the database
            var existingUser = myDbContext.AppUser
                .FirstOrDefault(u => u.Username == AddNewUserRequest.Username);

            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "This user does not exist.");
                return Page(); 
            }
        }
    }
}
