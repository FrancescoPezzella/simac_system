using System.Security.Claims;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.EmailServices;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class LogInModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private readonly UserService _userService;
    private readonly EmailService _emailService;

    [BindProperty]
    public AddLogInRequest AddNewLogInRequest { get; set; } = default!;

    public LogInModel(MyDbContext myDbContext, UserService userService, EmailService emailService)
    {
        _dbContext = myDbContext;
        _userService = userService;
        _emailService = emailService;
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
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == AddNewLogInRequest.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(AddNewLogInRequest.Password, user.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }

        var code = await _userService.GetTwoFactorCode(user.Username);

        await _emailService.SendEmailAsync(
            user.Email,
            "CAMIS: 2 Factor Authentication",
            $"Your two-factor authentication code is: {code}");

        return RedirectToPage("/Account/Verify", new { username = user.Username });

    }
}
