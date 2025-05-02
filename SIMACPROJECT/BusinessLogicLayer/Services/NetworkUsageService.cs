using System.Net.Http;
using System.Text.Json;
using BusinessLogicLayer.Models.ViewModels;

namespace BusinessLogicLayer.Services
{
    public class NetworkUsageService
    {
        private readonly HttpClient _httpClient;

        public NetworkUsageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<NetworkUsageViewModel?> GetNetworkUsageAsync()
        {
            var response = await _httpClient.GetAsync("/api/networkusagestub");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<NetworkUsageViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
