using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class SignUpModel : PageModel
{
    private readonly MyDbContext _dbContext;

    [BindProperty]
    public AddAccount AddNewUserRequest { get; set; } = default!;
    public SignUpService _accountService { get; set; }

    public SignUpModel(SignUpService accountService)
    {
        _accountService = accountService;
    }

    public void OnGet()
    {
    }

    public bool PasswordsMatch()
    {
        return AddNewUserRequest.Password == AddNewUserRequest.ConfirmPassword;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .FirstOrDefault()?.ErrorMessage;
            return Page();
        }

        if (!PasswordsMatch())
        {
            TempData["Error"] = "Passwords do not match.";
            return Page();
        }

        var result = await _accountService.CreateAccountAsync(AddNewUserRequest);

        if (result != null)
        {
            TempData["Error"] = result;
            return Page();
        }

        //var hashedPassword = BCrypt.Net.BCrypt.HashPassword(AddNewUserRequest.Password);

        //// Check if the username
        //var existingUser = _dbContext.Account
        //    .FirstOrDefault(u => u.Username == AddNewUserRequest.Username);

        //if (existingUser != null)
        //{
        //    TempData["Error"] = "This username already exists.";
        //    return Page();
        //}

        //// Check if the email already exists
        //var existingEmail = _dbContext.Account
        //    .FirstOrDefault(e => e.Email == AddNewUserRequest.Email);

        //if (existingEmail != null)
        //{
        //    TempData["Error"] = "This email is already in use.";
        //    return Page();
        //}

        //// Only validate phone number if provided (optional)
        //if (!string.IsNullOrEmpty(AddNewUserRequest.PhoneNumber))
        //{
        //    var existingPhoneNumber = _dbContext.Account
        //        .FirstOrDefault(p => p.PhoneNumber == AddNewUserRequest.PhoneNumber);

        //    if (existingPhoneNumber != null)
        //    {
        //        TempData["Error"] = "This phone number is already in use.";
        //        return Page();
        //    }
        //}

        //// Convert ViewModel to DomainModel
        //var usersDomainModel = new AccountModel
        //{
        //    Username = AddNewUserRequest.Username,
        //    Email = AddNewUserRequest.Email,
        //    PhoneNumber = AddNewUserRequest.PhoneNumber,
        //    Password = hashedPassword
        //};

        //_dbContext.Account.Add(usersDomainModel);
        //_dbContext.SaveChanges();

        return RedirectToPage("/Account/LogIn");
    }
}







