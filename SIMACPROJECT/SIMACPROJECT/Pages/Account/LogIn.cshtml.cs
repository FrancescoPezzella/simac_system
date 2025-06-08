using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account;
public class LogInModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private readonly UserService _userService;
    private readonly EmailService _emailService;

    private readonly IStringLocalizer<LogInModel> _localizer;

    public string PageTitle;
    public string EnterDetails;
    public string Username;
    public string Password;
    public string ButtonText;
    public string NoAccount;

    [BindProperty]
    public AddLogInRequest AddNewLogInRequest { get; set; } = default!;

    public LogInModel(MyDbContext myDbContext, UserService userService, EmailService emailService, IStringLocalizer<LogInModel> localizer)
    {
        _dbContext = myDbContext;
        _userService = userService;
        _emailService = emailService;
        _localizer = localizer;
    }

    public void OnGet()
    {
        PageTitle = _localizer["PageTitle"];
        EnterDetails = _localizer["EnterDetails"];
        Username = _localizer["Username"];
        Password = _localizer["Password"];
        ButtonText = _localizer["ButtonText"];
        NoAccount = _localizer["NoAccount"];
    }

    public async Task<IActionResult> OnPostAsync()
    {
        OnGet();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Check if the user exists in the database
        var user = await _dbContext.Account
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == AddNewLogInRequest.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(AddNewLogInRequest.Password, user.Password))
        {
            TempData["Error"] = "Invalid username or password.";
            return Page();
        }

        if (await _userService.TwoFactorIsEnabled(user.Username))
        {
            var code = await _userService.GetTwoFactorCode(user.Username);

            await _emailService.SendEmailAsync(
                user.Email,
                "CAMIS: 2 Factor Authentication",
                $"Your two-factor authentication code is: {code}");

            return RedirectToPage("/Account/Verify", new { username = user.Username });
        }

        var trackedUser = await _dbContext.Account.FirstAsync(u => u.Id == user.Id);
        trackedUser.LastLogin = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        await _userService.RemoveTwoFactorCode(user.Username);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
            IsPersistent = true
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

        return RedirectToPage("/WebSystem/Status");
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
