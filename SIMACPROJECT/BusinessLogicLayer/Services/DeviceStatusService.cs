using BusinessLogicLayer.Models.ViewModels;
using System.Net.Http.Json;

namespace BusinessLogicLayer.Services
{
    public class DeviceStatusService
    {
        private readonly HttpClient _httpClient;

        public DeviceStatusService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<DeviceStatusCardViewModel>> GetDeviceStatusesAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<DeviceStatusCardViewModel>>("/api/devicesstub");
            return result ?? new();
        }
    }
}