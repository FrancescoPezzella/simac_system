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

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string PhoneNumber { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public NotificationPreferences Notifications { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public bool IsEditMode { get; set; }

        public class NotificationPreferences
        {
            public bool Push { get; set; }
            public bool Email { get; set; }
            public bool SMS { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userProfile = await _userService.GetUserProfileAsync("francesco_pezzella"); // Replace with actual user

            if (userProfile == null) return NotFound();

            Username = userProfile.Username;
            Email = userProfile.Email;
            PhoneNumber = userProfile.PhoneNumber;
            Password = userProfile.Password;
            Notifications = new NotificationPreferences
            {
                Push = userProfile.PushNotifications,
                Email = userProfile.EmailNotifications,
                SMS = userProfile.SMSNotifications
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var updatedUser = new UserProfileDTO
            {
                Username = Username,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Password = Password,
                PushNotifications = Notifications.Push,
                EmailNotifications = Notifications.Email,
                SMSNotifications = Notifications.SMS
            };

            await _userService.UpdateUserProfileAsync(updatedUser);

            ViewData["Message"] = "Changes saved successfully!";
            IsEditMode = false;
            return Page();
        }
    }
}
