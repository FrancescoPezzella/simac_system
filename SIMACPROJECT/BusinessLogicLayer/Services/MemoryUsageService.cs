using System.Text.Json;
using BusinessLogicLayer.Models.ViewModels;

namespace BusinessLogicLayer.Services
{
    public class MemoryUsageService
    {
        private readonly HttpClient _httpClient;

        public MemoryUsageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<MemoryUsageViewModel?> GetMemoryUsageAsync()
        {
            var response = await _httpClient.GetAsync("/api/memoryusagestub");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<MemoryUsageViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
