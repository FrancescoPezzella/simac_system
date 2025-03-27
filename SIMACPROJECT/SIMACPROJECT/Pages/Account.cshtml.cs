using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class AccountModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        [BindProperty]
        public string PhoneNumber { get; set; }

        [BindProperty]
        public NotificationPreferences Notifications { get; set; } = new NotificationPreferences();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ViewData["Message"] = "Settings updated successfully!";
            return Page();
        }

        public class NotificationPreferences
        {
            public bool Email { get; set; }
            public bool SMS { get; set; }
            public bool Push { get; set; }
        }
    }
}
