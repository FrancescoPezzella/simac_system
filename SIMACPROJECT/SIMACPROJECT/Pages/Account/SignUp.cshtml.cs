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

        return RedirectToPage("/Account/LogIn");
    }
}







