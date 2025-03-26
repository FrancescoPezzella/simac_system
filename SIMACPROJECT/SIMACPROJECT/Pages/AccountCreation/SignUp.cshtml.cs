using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMACPROJECT.Data;
using SIMACPROJECT.ModelsHere.Domain;
using SIMACPROJECT.ModelsHere.ViewModels;

namespace SIMACPROJECT.Pages.AccountCreation;

public class SignUpModel : PageModel
{
    //With Entity Framework
    private readonly MyDbContext myDbContext;

    [BindProperty]
    public AddAppUser AddNewUserRequest { get; set; }

    public SignUpModel(MyDbContext myDbContext)
    {
        this.myDbContext = myDbContext;
    }

    public void OnGet()
    {

    }
    private bool PasswordsMatch()
    {
        return AddNewUserRequest.Password == AddNewUserRequest.ConfirmPassword;
    }

    public IActionResult OnPost()
    {
        //With Entity Framework

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!PasswordsMatch())
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return Page();
        }

        // Check if the username
        var existingUser = myDbContext.AppUser
            .FirstOrDefault(u => u.Username == AddNewUserRequest.Username);

        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "This username already exists.");
            return Page(); // Return the page to show the error
        }

        // Check if the email already exists
        var existingEmail = myDbContext.AppUser
            .FirstOrDefault(e => e.Email == AddNewUserRequest.Email);

        if (existingEmail != null)
        {
            ModelState.AddModelError(string.Empty, "This email has already been used.");
            return Page(); // Return the page to show the error
        }

        // Convert ViewModel to DomainModel
        var usersDomainModel = new AppUserModel
        {
            Username = AddNewUserRequest.Username,
            Email = AddNewUserRequest.Email,
            Password = AddNewUserRequest.Password
        };

        myDbContext.AppUser.Add(usersDomainModel);
        myDbContext.SaveChanges();

        ViewData["Message"] = $"Successfully created account {AddNewUserRequest.Username}";

        return Page();
    }
}







