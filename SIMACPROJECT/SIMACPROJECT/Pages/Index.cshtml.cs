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

            var username = User.Identity?.Name;

            var resultTwo = await _permissionService.GetRolePermissionsAsync(username);

            if (!string.IsNullOrEmpty(resultTwo.RolePermissions?.Name) || resultTwo.RolePermissions != null)
            {
                HasRole = true;
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (HasRole)
            {
                return RedirectToPage("/WebSystem/Status");
            }
            // Safety layer, shouldn't be accessible
            return RedirectToPage("/Account/LogIn");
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
