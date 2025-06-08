using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages
{
    public class ContactUsModel : PageModel
    {
        private readonly IStringLocalizer<ContactUsModel> _localizer;

        public string PageTitle;
        public string Header;
        public string Email;
        public string Availability;
        public string Location;
        public ContactUsModel(IStringLocalizer<ContactUsModel> localizer)
        {
            _localizer = localizer;
        }
        public void OnGet()
        {
            PageTitle = _localizer["PageTitle"];
            Header = _localizer["Header"];
            Email = _localizer["Email"];
            Availability = _localizer["Availability"];
            Location = _localizer["Location"];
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
    }
    
    
}
