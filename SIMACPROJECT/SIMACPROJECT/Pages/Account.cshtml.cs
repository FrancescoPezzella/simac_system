using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class AccountModel : PageModel
    {
        public string Username { get; set; } = "john_doe";
        public string Email { get; set; } = "john@example.com";
        public string PhoneNumber { get; set; } = "+1 555 123 4567";

        [BindProperty]
        public NotificationPreferences Notifications { get; set; } = new NotificationPreferences();

        public class NotificationPreferences
        {
            public bool Push { get; set; }
            public bool Email { get; set; }
            public bool SMS { get; set; }
        }

        public void OnGet()
        {
            Notifications = new NotificationPreferences
            {
                Push = true,
                Email = false,
                SMS = true
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ViewData["Message"] = "Preferences saved successfully!";
            return Page();
        }
    }
}
