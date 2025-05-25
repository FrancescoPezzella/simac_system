using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account;
public class SignUpModel : PageModel
{
    private readonly MyDbContext _dbContext;
    private readonly IStringLocalizer<SignUpModel> _localizer;

    [BindProperty]
    public AddAccount AddNewUserRequest { get; set; } = default!;
    public SignUpService _accountService { get; set; }

    public string Heading;
    public string Username;
    public string Email;
    public string PhoneNumber;
    public string Password;
    public string ConfirmPassword;
    public string ButtonText;
    public string AlreadyHaveAccount;

    public SignUpModel(SignUpService accountService, IStringLocalizer<SignUpModel> localizer)
    {
        _accountService = accountService;
        _localizer = localizer;
    }

    public void OnGet()
    {
        Heading = _localizer["Heading"];
        Username = _localizer["Username"];
        Email = _localizer["Email"];
        PhoneNumber = _localizer["PhoneNumber"];
        Password = _localizer["Password"];
        ConfirmPassword = _localizer["ConfirmPassword"];
        ButtonText = _localizer["ButtonText"];
        AlreadyHaveAccount = _localizer["AlreadyHaveAccount"];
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

        return RedirectToPage("/Account/LogIn");
    }
}







