using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using BCrypt.Net;

namespace SIMACPROJECT.Pages;

public class SignUp : PageModel
{
    private readonly UserManager _userManager;

    public SignUp(UserManager userManager)
    {
        _userManager = userManager;
    }

    public string Message { get; set; }

    [BindProperty]
    public string Username { get; set; }
    
    [BindProperty]
    public string Email { get; set; }
    
    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public string ConfirmPassword { get; set; }
    public string HashedPassword { get; set; }
    
    
    public void OnGet()
    {
        
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        foreach (UserModel user in _userManager.GetAllUsers())
        {
            if (user.Name == Username)
            {
                Message = "Username already in use";
                return Page();
            }
        }

        if (Password != ConfirmPassword)
        {
            Message = "Passwords do not match";
            return Page();
        }

        HashedPassword = BCrypt.Net.BCrypt.HashPassword(Password);
        _userManager.AddUser(new UserModel {Name = Username, Email = Email, Password = HashedPassword});
        return RedirectToPage("/LogIn");
    }
}







