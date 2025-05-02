using BusinessLogicLayer.Models.DTOs;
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

        [BindProperty]
        public UserProfileDTO UserProfileDTO { get; set; } = new UserProfileDTO();

        [BindProperty]
        public PhoneNumberDTO PhoneNumberDTO { get; set; } = new PhoneNumberDTO();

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

            UserProfileDTO = profile;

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

            var existingProfile = await _userService.GetUserProfileAsync(currentUser);
            if (existingProfile == null)
            {
                return NotFound();
            }

            // Only validate if a value is entered!
            if (!string.IsNullOrEmpty(PhoneNumberDTO.PhoneNumber))
            {
                TryValidateModel(PhoneNumberDTO, nameof(PhoneNumberDTO));

                if (ModelState[$"{nameof(PhoneNumberDTO)}.{nameof(PhoneNumberDTO.PhoneNumber)}"]?.Errors.Count > 0)
                {
                    // Repopulate the planet
                    UserProfileDTO = existingProfile;
                    return Page();
                }
            }

            // DOESN'T modify the existing Data
            var updateRequest = new UserProfileDTO
            {
                Username = currentUser,
                Email = existingProfile.Email,
                // Use new phone if provided, otherwise keep existing one
                PhoneNumber = string.IsNullOrEmpty(PhoneNumberDTO.PhoneNumber)
                    ? existingProfile.PhoneNumber
                    : PhoneNumberDTO.PhoneNumber,
                PushNotifications = UserProfileDTO.PushNotifications,
                EmailNotifications = UserProfileDTO.EmailNotifications,
                SMSNotifications = UserProfileDTO.SMSNotifications
            };

            var result = await _userService.UpdateUserProfileAsync(updateRequest);

            if (result != null)
            {
                TempData["Error"] = result;
                UserProfileDTO.Email = existingProfile.Email;
                return Page();
            }

            TempData["Success"] = "Settings updated successfully.";
            return RedirectToPage();
        }
    }
}
