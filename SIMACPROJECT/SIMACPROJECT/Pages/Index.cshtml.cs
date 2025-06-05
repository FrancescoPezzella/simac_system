using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PagePermissionService _permissionService;
        private readonly IStringLocalizer<IndexModel> _localizer;

        public string FirstAvailablePage { get; set; }
        public bool HasRole { get; set; }

        public string PageTitle;
        public string WelcomeHeader;
        public string SubHeader;
        public string ButtonText;

        public IndexModel(PagePermissionService permissionService, IStringLocalizer<IndexModel> localizer)
        {
            _permissionService = permissionService;
            _localizer = localizer;
        }

        public async Task<IActionResult> OnGet()
        {
            PageTitle = _localizer["PageTitle"];
            WelcomeHeader = _localizer["WelcomeHeader"];
            SubHeader = _localizer["SubHeader"];
            ButtonText = _localizer["ButtonText"];

            await DetermineRole();

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            await DetermineRole();

            if (HasRole)
            {
                return RedirectToPage(FirstAvailablePage);
            }

            // Safety layer, shouldn't be accessible
            return RedirectToPage("/Account/LogIn");
        }

        public async Task DetermineRole()
        {
            var username = User.Identity?.Name;

            var resultTwo = await _permissionService.GetRolePermissionsAsync(username);

            if (!string.IsNullOrEmpty(resultTwo.RolePermissions?.Name) || resultTwo.RolePermissions != null)
            {
                HasRole = true;
            }

            if (resultTwo.HasStatusPageAccess)
            {
                FirstAvailablePage = "/WebSystem/Status";
            }
            else if (resultTwo.HasRolesPageAccess)
            {
                FirstAvailablePage = "/WebSystem/Roles";
            }
            else if (resultTwo.HasHistoryPageAccess)
            {
                FirstAvailablePage = "/WebSystem/History";
            }
            else if (resultTwo.HasAnalyticsPageAccess)
            {
                FirstAvailablePage = "/WebSystem/Analytics";
            }
            else if (resultTwo.HasNotificationsPageAccess)
            {
                FirstAvailablePage = "/WebSystem/Notifications";
            }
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
