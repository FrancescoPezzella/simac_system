using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account;
public class SignUpModel : PageModel
{
    [BindProperty]
    public AddAccount AddNewUserRequest { get; set; } = default!;
    public SignUpService _accountService { get; set; }
    private readonly IStringLocalizer<SignUpModel> _localizer;

    public string PageTitle;
    public string EnterDetails;
    public string Username;
    public string Email;
    public string PhoneNumber;
    public string Password;
    public string ConfirmPassword;
    public string ButtonText;
    public string AlreadyAccount;

    public SignUpModel(SignUpService accountService, IStringLocalizer<SignUpModel> localizer)
    {
        _accountService = accountService;
        _localizer = localizer;
    }

    public void OnGet()
    {
        PageTitle = _localizer["PageTitle"];
        EnterDetails = _localizer["EnterDetails"];
        Username = _localizer["Username"];
        Email = _localizer["Email"];
        PhoneNumber = _localizer["PhoneNumber"];
        Password = _localizer["Password"];
        ConfirmPassword = _localizer["ConfirmPassword"];
        ButtonText = _localizer["ButtonText"];
        AlreadyAccount = _localizer["AlreadyAccount"];
    }

    public bool PasswordsMatch()
    {
        return AddNewUserRequest.Password == AddNewUserRequest.ConfirmPassword;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        OnGet();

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

    public IActionResult OnPostSetLanguage(string culture)
    {
        if (!string.IsNullOrEmpty(culture))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                }
            );
        }

        return Redirect(Request.Headers["Referer"].ToString());
    }
}