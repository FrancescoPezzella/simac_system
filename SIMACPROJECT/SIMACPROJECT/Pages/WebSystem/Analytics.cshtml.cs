using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class AnalyticsModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly UserService _userService;

        public AnalyticsModel(HttpClient httpClient, IConfiguration config, UserService userService)
        {
            _httpClient = httpClient;
            _config = config;
            _userService = userService;
        }

        public async Task<IActionResult> OnGet()
        {
            var username = User.Identity?.Name;

            var role = await _userService.GetRoleFromUsernameAsync(username);
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public async Task<JsonResult> OnGetMetricData(string metricType)
        {
            try
            {
                var apiUrl = _config["ApiEndpoints:Metrics"];
                var response = await _httpClient.GetFromJsonAsync<dynamic>($"{apiUrl}/{metricType}");
                return new JsonResult(response);
            }
            catch (Exception ex)
            {
                return new JsonResult(new { error = ex.Message });
            }
        }
    }
}