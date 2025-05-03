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
        private readonly IStringLocalizer<IndexModel> _localizer;


        private readonly MyDbContext _dbContext;
        private readonly UserService _userService;

        public string Role { get; set; }
        public string Title => _localizer["Title"];
        public string WelcomeMessage => _localizer["WelcomeMessage"];
        public string SubMessage => _localizer["SubMessage"];
        public string ButtonText => _localizer["ButtonText"];


        public IndexModel( ILogger<IndexModel> logger, MyDbContext dbContext, UserService userService, IStringLocalizer<IndexModel> localizer)
        {
            _logger = logger;
            _dbContext = dbContext;
            _userService = userService;
            _localizer = localizer;
        }


        public async Task OnGet()
        {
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

            return RedirectToPage("/System/Status");
        }

        public IActionResult OnPostSetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl);
        }
    }
}
