using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace SIMACPROJECT.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserService _userService;

        public ProfileModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public UserProfileDTO UserProfile { get; set; } = new UserProfileDTO();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUser = User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUser))
            {
                return NotFound();
            }

            var profile = await _userService.GetUserProfileAsync(currentUser);
            if (profile == null)
            {
                return NotFound();
            }
            UserProfile = profile;

            if (TempData["Message"] != null)
            {
                ViewData["Message"] = TempData["Message"];
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Get the current logged-in username.
            var currentUser = User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUser))
            {
                return NotFound();
            }

            // Load the existing profile from the DB.
            var existingProfile = await _userService.GetUserProfileAsync(currentUser);
            if (existingProfile == null)
            {
                return NotFound();
            }

            // Update the Phone Number field and notification settings from the bound model.
            existingProfile.PhoneNumber = UserProfile.PhoneNumber;
            existingProfile.PushNotifications = UserProfile.PushNotifications;
            existingProfile.EmailNotifications = UserProfile.EmailNotifications;
            existingProfile.SMSNotifications = UserProfile.SMSNotifications;

            // Now update the database.
            await _userService.UpdateUserProfileAsync(existingProfile);

            // Refresh the profile to confirm changes.
            var profile = await _userService.GetUserProfileAsync(currentUser);
            if (profile == null)
            {
                return NotFound();
            }

            UserProfile = profile;
            TempData["Message"] = "Settings updated successfully.";
            return RedirectToPage("/Account/Profile");
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostDeleteAccountAsync()
        {
            var username = User.Identity?.Name ?? string.Empty;

            if (username == string.Empty)
            {
                return NotFound();
            }

            await _userService.DeleteAccountAsync(username);

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Index");
        }
    }
}
