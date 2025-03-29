using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class ProfileModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = "francesco_pezzella";
        
        [BindProperty]
        public string Email { get; set; } = "francesco.pezzella15@gmail.com";
        
        [BindProperty]
        public string PhoneNumber { get; set; } = "+31 6 1234567";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public NotificationPreferences Notifications { get; set; } = new NotificationPreferences();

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
            Notifications = new NotificationPreferences
            {
                Push = false,
                Email = false,
                SMS = false
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //halo halo, please save changes to database here 

            ViewData["Message"] = "Changes saved successfully!";
            IsEditMode = false;
            return Page();
        }
    }
}
