using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class AnalyticsModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        private PagePermissionService _permissionService;
        private readonly IStringLocalizer<AnalyticsModel> _localizer;

        public string PageTitle;
        public string Header;
        public string ActivityTrend;
        public string Metric;
        public string GPUUsage;
        public string MemoryUsage;
        public string Temperature;
        public string Disk;
        public string DisconnectedDevices;
        public string LastUpdated;

        public AnalyticsModel(HttpClient httpClient, IConfiguration config,
            PagePermissionService permissionService, IStringLocalizer<AnalyticsModel> localizer)
        {
            _httpClient = httpClient;
            _config = config;
            _permissionService = permissionService;
            _localizer = localizer;
        }

        public async Task<IActionResult> OnGet()
        {
            PageTitle = _localizer["PageTitle"];
            Header = _localizer["Header"];
            ActivityTrend = _localizer["ActivityTrend"];
            Metric = _localizer["Metric"];
            GPUUsage = _localizer["GPUUsage"];
            MemoryUsage = _localizer["MemoryUsage"];
            Temperature = _localizer["Temperature"];
            Disk = _localizer["Disk"];
            DisconnectedDevices = _localizer["DisconnectedDevices"];
            LastUpdated = _localizer["LastUpdated"];

            // Role permission feature
            var username = User.Identity?.Name;

            var resultTwo = await _permissionService.GetRolePermissionsAsync(username);

            if (!resultTwo.HasAnalyticsPageAccess)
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