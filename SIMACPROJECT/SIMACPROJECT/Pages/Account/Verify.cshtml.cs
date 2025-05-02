using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.MinimalApi;

public class VerifyModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private readonly UserService _userService;

    [BindProperty]
    public string Code { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public string? Username { get; set; }
    
    public VerifyModel(MyDbContext myDbContext, UserService userService)
    {
        _dbContext = myDbContext;
        _userService = userService;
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

            return RedirectToPage("/System/Status");
        }

        ViewData["ErrorMessage"] = "Invalid code. Please try again.";
        return Page();
    }
    
}
