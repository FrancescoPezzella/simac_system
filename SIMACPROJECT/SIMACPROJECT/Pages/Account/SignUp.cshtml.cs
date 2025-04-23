using BusinessLogicLayer.Models;
using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class SignUpModel : PageModel
{
    private readonly MyDbContext myDbContext;

    [BindProperty]
    public AddAccount AddNewUserRequest { get; set; } = default!;

    public SignUpModel(MyDbContext myDbContext)
    {
        this.myDbContext = myDbContext;
    }

    public void OnGet()
    {

    }
    public bool PasswordsMatch()
    {
        return AddNewUserRequest.Password == AddNewUserRequest.ConfirmPassword;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!PasswordsMatch())
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return Page();
        }

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(AddNewUserRequest.Password);

        // Check if the username
        var existingUser = myDbContext.Account
            .FirstOrDefault(u => u.Username == AddNewUserRequest.Username);

        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "This username already exists.");
            return Page();
        }

        // Check if the email already exists
        var existingEmail = myDbContext.Account
            .FirstOrDefault(e => e.Email == AddNewUserRequest.Email);

        if (existingEmail != null)
        {
            ModelState.AddModelError(string.Empty, "This email has already been used.");
            return Page();
        }

        var existingPhoneNumber = myDbContext.Account
            .FirstOrDefault(p => p.PhoneNumber == AddNewUserRequest.PhoneNumber);

        if (existingPhoneNumber != null)
        {
            ModelState.AddModelError(string.Empty, "This phone number has already been used.");
            return Page();
        }
        // Convert ViewModel to DomainModel
        var usersDomainModel = new AccountModel
        {
            Username = AddNewUserRequest.Username,
            Email = AddNewUserRequest.Email,
            PhoneNumber = AddNewUserRequest.PhoneNumber,
            Password = hashedPassword
        };

        myDbContext.Account.Add(usersDomainModel);
        myDbContext.SaveChanges();

        ViewData["Message"] = $"Successfully created account {AddNewUserRequest.Username}";

        return RedirectToPage("/Account/LogIn");
    }
}







