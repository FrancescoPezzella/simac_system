using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class LogInModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private UserService _userService;

    [BindProperty]
    public AddLogInRequest AddNewLogInRequest { get; set; } = default!;

    public LogInModel(MyDbContext myDbContext, UserService userService)
    {
        _dbContext = myDbContext;
        _userService = userService;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Check if the user exists in the database
        var user = await _dbContext.Account
            .FirstOrDefaultAsync(u => u.Username == AddNewLogInRequest.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(AddNewLogInRequest.Password, user.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }

        // Update last login timestamp
        user.LastLogin = DateTime.Now;
        _dbContext.Account.Update(user);
        await _dbContext.SaveChangesAsync();

        // Create claims for the authenticated user
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
            IsPersistent = true // Cookies remain after browser is closed
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

        ViewData["Message"] = $"Successfully logged in as {user.Username}";

        return RedirectToPage("/System/Status");

    }
}
