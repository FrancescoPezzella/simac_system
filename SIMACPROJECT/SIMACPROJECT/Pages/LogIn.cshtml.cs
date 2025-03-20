using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SIMACPROJECT;
using BCrypt.Net;

public class LogInModel : PageModel
{
    private readonly UserManager _userManager;

    public LogInModel(UserManager userManager)
    {
        _userManager = userManager;
    }
    
    [BindProperty]
    public string Username { get; set; }
    
    [BindProperty]
    public string Password { get; set; }
    
    public string ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        foreach (var user in _userManager.GetAllUsers())
        {
            if (user.Name == Username && BCrypt.Net.BCrypt.Verify(Password, user.Password))
            {
                Response.Cookies.Append("LogIn", Username, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddMinutes(1),
                    HttpOnly = true,
                    Secure = true
                });
                return RedirectToPage("/Index");
            }
        }

        ErrorMessage = "Invalid username or password";
        return Page();
    }
    
}
