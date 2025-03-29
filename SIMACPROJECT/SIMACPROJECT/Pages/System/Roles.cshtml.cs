using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class RolesModel : PageModel
    {
        //private readonly UserManager userManager;
        //private readonly RoleManager roleManager; // This is not used for anything, yet
        //public List<UserModel> Users { get; set; } = new List<UserModel>();
        ////public List<string> ManagedUsers { get; set; } = new List<string>();
        //public string NewUserRole { get; set; }

        //public RolesModel(UserManager _userManager, RoleManager _roleManager)
        //{
        //    this.userManager = _userManager;
        //    this.roleManager = _roleManager;
        //}

        //public void OnGet()
        //{
        //    Users = userManager.GetAllUsers().ToList();
        //    //ManagedUsers = 
        //}

        //public IActionResult OnPost(string Username, string UserRole)
        //{
        //    // Check if the user exists using UserManager
        //    var existingUser = userManager.GetUserByUsername(Username);

        //    if (existingUser == null)
        //    {
        //        ModelState.AddModelError(string.Empty, "This user does not exist.");
        //        return Page();
        //    }

        //    Users.Add(existingUser);

        //    return Page();

        //}
    }
}
