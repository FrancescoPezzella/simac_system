using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserService _userService;
        private readonly IStringLocalizer<ProfileModel> _localizer;

        public string AccSettings;
        public string ProfileInfo;
        public string Username;
        public string Email;
        public string PhoneNumber;
        public string NotificationSettings;
        public string PushNotifications;
        public string EmailNotifications;
        public string SMSNotifications;
        public string SaveBtnText;
        public string LogoutBtn;
        public string DeleteText;
        public string DeleteAccountBtn;
        public string ConfirmDeleteBtn;
        public string AreYouSureText;
        public string CancelText;
        public string YesApproval;

        public ProfileModel(UserService userService, IStringLocalizer<ProfileModel> localizer)
        {
            _userService = userService;
            _localizer = localizer;
        }

        [BindProperty]
        public UserProfileDTO UserProfileDTO { get; set; } = new UserProfileDTO();

        [BindProperty]
        public PhoneNumberDTO PhoneNumberDTO { get; set; } = new PhoneNumberDTO();

        public async Task<IActionResult> OnGetAsync()
        {
            AccSettings = _localizer["AccSettings"];
            ProfileInfo = _localizer["ProfileInfo"];
            Username = _localizer["Username"];
            Email = _localizer["Email"];
            PhoneNumber = _localizer["PhoneNumber"];
            NotificationSettings = _localizer["NotificationSettings"];
            PushNotifications = _localizer["PushNotifications"];
            EmailNotifications = _localizer["EmailNotifications"];
            SMSNotifications = _localizer["SMSNotifications"];
            SaveBtnText = _localizer["SaveBtnText"];
            LogoutBtn = _localizer["LogoutBtn"];
            DeleteText = _localizer["DeleteText"];
            DeleteAccountBtn = _localizer["DeleteAccountBtn"];
            ConfirmDeleteBtn = _localizer["ConfirmDeleteBtn"];
            AreYouSureText = _localizer["AreYouSureText"];
            CancelText = _localizer["CancelText"];
            YesApproval = _localizer["YesApproval"];
            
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
                UserProfileDTO = existingProfile;
                return Page();
            }

            TempData["Success"] = "Settings updated successfully.";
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
