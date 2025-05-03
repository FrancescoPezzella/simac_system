using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class SignUpModel : PageModel
{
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

        // User is also logged in automatically

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, AddNewUserRequest.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
            IsPersistent = true
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

        return RedirectToPage("/Index");
    }
}







