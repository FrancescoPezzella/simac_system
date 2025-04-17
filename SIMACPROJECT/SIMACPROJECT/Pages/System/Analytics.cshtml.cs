using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class AnalyticsModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public AnalyticsModel(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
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