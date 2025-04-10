using BusinessLogicLayer.ViewModels.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserService _userService;

        public ProfileModel(UserService userService)
        {
            _userService = userService;
        }

        // Use a single property to hold all profile data.
        public UserProfileDTO UserProfile { get; set; } = new UserProfileDTO();

        public async Task<IActionResult> OnGetAsync()
        {
            // Retrieve the current logged-in username.
            var currentUser = User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUser))
            {
                return NotFound();
            }

            // Retrieve profile based on the current username.
            var profile = await _userService.GetUserProfileAsync(currentUser);
            if (profile == null)
            {
                return NotFound();
            }

            UserProfile = profile;
            return Page();
        }
    }
}
