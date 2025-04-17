using System.Net.Http;
using System.Text.Json;
using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services
{
    public class CpuUsageService
    {
        private readonly HttpClient _httpClient;

        public CpuUsageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CpuUsageViewModel?> GetCpuUsageAsync()
        {
            var response = await _httpClient.GetAsync("/api/cpuusagestub");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CpuUsageViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        }
    }
}
