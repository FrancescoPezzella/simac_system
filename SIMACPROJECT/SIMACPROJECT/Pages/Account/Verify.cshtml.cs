using System.Security.Claims;
using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account;
public class VerifyModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private readonly UserService _userService;
    
    private readonly IStringLocalizer<VerifyModel> _localizer;

    [BindProperty]
    public string Code { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Username { get; set; }
    
    public string PageTitle;
    public string Header;
    public string EnterCode;
    public string SendBtn;

    public VerifyModel(MyDbContext myDbContext, UserService userService, IStringLocalizer<VerifyModel> localizer)
    {
        _dbContext = myDbContext;
        _userService = userService;
        _localizer = localizer;
    }
    
    public void OnGet()
    {
        PageTitle = _localizer["PageTitle"];
        Header = _localizer["Header"];
        EnterCode = _localizer["EnterCode"];
        SendBtn = _localizer["SendBtn"];
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _dbContext.Account.FirstOrDefaultAsync(u => u.Username == Username);

        if (user != null && user.TwoFactorCode == Code)
        {
            user.LastLogin = DateTime.Now;
            _dbContext.Account.Update(user);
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

            ViewData["Message"] = $"Successfully logged in as {user.Username}";

            return RedirectToPage("/WebSystem/Status");
        }

        ViewData["ErrorMessage"] = "Invalid code. Please try again.";
        return Page();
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
