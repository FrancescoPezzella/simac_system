using BusinessLogicLayer.Services;
using DataAccessLayer.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages
{
    public class IndexModel : PageModel
    {
        // We're not logging so this can be removed from default pages
        private readonly ILogger<IndexModel> _logger;

        private readonly MyDbContext _dbContext;
        private readonly UserService _userService;
        private readonly IStringLocalizer<IndexModel> _localizer;

        public string Role { get; set; }

        public string PageTitle;
        public string WelcomeHeader;
        public string SubHeader;
        public string ButtonText;

        public IndexModel(ILogger<IndexModel> logger, MyDbContext myDbContext, UserService userService, IStringLocalizer<IndexModel> localizer)
        {
            _logger = logger;
            _dbContext = myDbContext;
            _userService = userService;
            _localizer = localizer;
        }

        public async Task OnGet()
        {
            PageTitle = _localizer["PageTitle"];
            WelcomeHeader = _localizer["WelcomeHeader"];
            SubHeader = _localizer["SubHeader"];
            ButtonText = _localizer["ButtonText"];
            
            var username = User.Identity?.Name;
            Role = await _userService.GetRoleFromUsernameAsync(username);
        }

        public IActionResult OnPost()
        {
            // Retrieve the logged-in user's username
            var username = User.Identity.Name;

            var user = _dbContext.Account
                .Where(u => u.Username == username)
                .Select(u => new { u.Id, u.Username })
                .FirstOrDefault();

            if (user == null)
            {
                return RedirectToPage("/Account/LogIn");
            }

            return RedirectToPage("/WebSystem/Status");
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
