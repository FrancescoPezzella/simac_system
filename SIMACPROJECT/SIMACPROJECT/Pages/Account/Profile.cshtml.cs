using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserService _userService;
        private readonly IStringLocalizer<ProfileModel> _localizer;

        public string PageTitle;
        public string Header;
        public string ProfileInfo;
        public string Username;
        public string Email;
        public string PhoneNumber;
        public string NotificationSettings;
        public string PushNotifications;
        public string EmailNotifications;
        public string SMSNotifications;
        public string SecuritySettingsText;
        public string Enable2FA;
        public string SystemSettings;
        public string RefreshSpeed;
        public string SaveSettings;
        public string AccountControls;
        public string Logout;
        public string DeleteAccount;
        public string ConfirmAccDel;
        public string AreYouSure;
        public string Cancel;
        public string YesDelete;
        public string SwitchLanguage;

        public ProfileModel(UserService userService, IStringLocalizer<ProfileModel> localizer)
        {
            _userService = userService;
            _localizer = localizer;
        }

        [BindProperty]
        public UserProfileDTO UserProfileDTO { get; set; } = new UserProfileDTO();

        [BindProperty]
        public PhoneNumberDTO PhoneNumberDTO { get; set; } = new PhoneNumberDTO();

        [BindProperty]
        public int SystemRefreshSpeed { get; set; } = -1;

        public async Task<IActionResult> OnGetAsync()
        {
            PageTitle = _localizer["PageTitle"];
            Header = _localizer["Header"];
            ProfileInfo = _localizer["ProfileInfo"];
            Username = _localizer["Username"];
            Email = _localizer["Email"];
            PhoneNumber = _localizer["PhoneNumber"];
            NotificationSettings = _localizer["NotificationSettings"];
            PushNotifications = _localizer["PushNotifications"];
            EmailNotifications = _localizer["EmailNotifications"];
            SMSNotifications = _localizer["SMSNotifications"];
            SecuritySettingsText = _localizer["SecuritySettingsText"];
            Enable2FA = _localizer["Enable2FA"];
            SystemSettings = _localizer["SystemSettings"];
            RefreshSpeed = _localizer["RefreshSpeed"];
            SaveSettings = _localizer["SaveSettings"];
            AccountControls = _localizer["AccountControls"];
            Logout = _localizer["Logout"];
            DeleteAccount = _localizer["DeleteAccount"];
            ConfirmAccDel = _localizer["ConfirmAccDel"];
            AreYouSure = _localizer["AreYouSure"];
            Cancel = _localizer["Cancel"];
            YesDelete = _localizer["YesDelete"];
            SwitchLanguage = _localizer["SwitchLanguage"];
            
            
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

            SystemRefreshSpeed = await _userService.SystemRefreshSpeed(User.Identity.Name);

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
                SMSNotifications = UserProfileDTO.SMSNotifications,
                TwoFactorAuthentification = UserProfileDTO.TwoFactorAuthentification,
                SystemRefreshSpeed = UserProfileDTO.SystemRefreshSpeed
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

        public IActionResult OnPostSetLanguage(string culture)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1)
                    }
                );
            }

            return Redirect(Request.Headers["Referer"].ToString());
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
