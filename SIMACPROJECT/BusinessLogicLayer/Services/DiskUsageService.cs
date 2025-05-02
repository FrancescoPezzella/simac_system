using System.Net.Http;
using System.Text.Json;
using BusinessLogicLayer.Models.ViewModels;

namespace BusinessLogicLayer.Services
{
    public class DiskUsageService
    {
        private readonly HttpClient _httpClient;

        public DiskUsageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DiskUsageViewModel?> GetDiskUsageAsync()
        {
            var response = await _httpClient.GetAsync("/api/diskusagestub");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<DiskUsageViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
