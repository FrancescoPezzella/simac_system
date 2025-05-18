using BusinessLogicLayer.Models.ViewModels;

namespace BusinessLogicLayer.Interfaces
{
    public interface ISystemMetricsProvider
    {
        Task<CpuUsageViewModel?> GetCpuUsageAsync();
        Task<MemoryUsageViewModel?> GetMemoryUsageAsync();
        Task<DiskUsageViewModel?> GetDiskUsageAsync();
        Task<NetworkUsageViewModel?> GetNetworkUsageAsync();
    }
}
