using BusinessLogicLayer.Services;

namespace SIMACPROJECT.ServiceRegistrations
{
    public static class StubApiClients
    {
        public static void AddStubApiClients(this IServiceCollection services, IConfiguration config)
        {
            var baseUrl = config["StubApi:BaseUrl"];

            services.AddHttpClient<CpuUsageService>(client =>
                client.BaseAddress = new Uri(baseUrl));

            services.AddHttpClient<MemoryUsageService>(client =>
                client.BaseAddress = new Uri(baseUrl));

            services.AddHttpClient<DiskUsageService>(client =>
                client.BaseAddress = new Uri(baseUrl));

            services.AddHttpClient<NetworkUsageService>(client =>
                client.BaseAddress = new Uri(baseUrl));

            services.AddHttpClient<DeviceStatusService>(client =>
                client.BaseAddress = new Uri(baseUrl));
        }
    }
}
