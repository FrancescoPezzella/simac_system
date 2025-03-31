using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SIMACPROJECT.Data;
using SIMACPROJECT.ModelsHere.ViewModels;

public class LogInModel : PageModel
{
    //With Entity Framework
    private readonly MyDbContext _dbContext;

    [BindProperty]
    public AddLoginRequest AddNewLogInRequest { get; set; }

    public LogInModel(MyDbContext myDbContext)
    {
        this._dbContext = myDbContext;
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
        var user = await _dbContext.AppUser
            .FirstOrDefaultAsync(u => u.Username == AddNewLogInRequest.Username);

        if (user == null || user.Password != AddNewLogInRequest.Password) // Replace with hashed password check in production
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }

        // Create claims for the authenticated user
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1),
            IsPersistent = true // Cookies remain after browser is closed
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

        ViewData["Message"] = $"Successfully logged in as {user.Username}";

        return RedirectToPage("/Index");

    }
}
