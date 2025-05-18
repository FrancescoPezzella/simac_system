using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Models.ViewModels;

namespace BusinessLogicLayer.Services
{
    public class SystemMetricsProvider : ISystemMetricsProvider
    {
        private readonly CpuUsageService _cpu;
        private readonly MemoryUsageService _memory;
        private readonly DiskUsageService _disk;
        private readonly NetworkUsageService _network;

        public SystemMetricsProvider(
            CpuUsageService cpu,
            MemoryUsageService memory,
            DiskUsageService disk,
            NetworkUsageService network)
        {
            _cpu = cpu;
            _memory = memory;
            _disk = disk;
            _network = network;
        }

        public Task<CpuUsageViewModel?> GetCpuUsageAsync() => _cpu.GetCpuUsageAsync();
        public Task<MemoryUsageViewModel?> GetMemoryUsageAsync() => _memory.GetMemoryUsageAsync();
        public Task<DiskUsageViewModel?> GetDiskUsageAsync() => _disk.GetDiskUsageAsync();
        public Task<NetworkUsageViewModel?> GetNetworkUsageAsync() => _network.GetNetworkUsageAsync();
    }
}
