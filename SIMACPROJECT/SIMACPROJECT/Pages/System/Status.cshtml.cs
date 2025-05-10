using BusinessLogicLayer.Models.ViewModels;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class Status : PageModel
    {
        private readonly CpuUsageService _cpuService;
        private readonly MemoryUsageService _memoryService;
        private readonly DiskUsageService _diskService;
        private readonly NetworkUsageService _networkService;
        private readonly UserService _userService;
        private readonly DeviceStatusService _deviceService;

        public List<SystemStatusCardViewModel> StatusCards { get; set; } = new();
        public List<DeviceStatusCardViewModel> DeviceCards { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Tab { get; set; } = "system";
        [BindProperty(SupportsGet = true)] public string? SortBy { get; set; }
        [BindProperty(SupportsGet = true)] public bool SortDesc { get; set; }
        [BindProperty(SupportsGet = true)] public string? FilterCritical { get; set; }

        public Status(
            CpuUsageService cpuService,
            MemoryUsageService memoryService,
            DiskUsageService diskService,
            NetworkUsageService networkService,
            UserService userService,
            DeviceStatusService deviceService)
        {
            _cpuService = cpuService;
            _memoryService = memoryService;
            _diskService = diskService;
            _networkService = networkService;
            _userService = userService;
            _deviceService = deviceService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var username = User.Identity?.Name;
            var role = await _userService.GetRoleFromUsernameAsync(username);
            if (string.IsNullOrEmpty(role)) return RedirectToPage("/Index");

            SortBy ??= Tab == "device" ? "DeviceId" : "Name";

            var cpu = await _cpuService.GetCpuUsageAsync();
            var mem = await _memoryService.GetMemoryUsageAsync();
            var disk = await _diskService.GetDiskUsageAsync();
            var net = await _networkService.GetNetworkUsageAsync();
            DeviceCards = await _deviceService.GetDeviceStatusesAsync();

            StatusCards = new List<SystemStatusCardViewModel>
            {
                new()
                {
                    Name = "CPU Usage",
                    UsagePercentage = cpu.UsagePercentage,
                    Timestamp = cpu.Timestamp.ToString("G"),
                    Critical = cpu.Critical,
                    Info = new() { {"Cores", cpu.Cores.ToString()}, {"Critical", cpu.Critical ? "Yes" : "No"} }
                },
                new()
                {
                    Name = "Memory Usage",
                    UsagePercentage = mem.UsagePercentage,
                    Timestamp = mem.Timestamp.ToString("G"),
                    Critical = mem.Critical,
                    Info = new() { {"Total Memory", mem.TotalMemoryGB + " GB"}, {"Critical", mem.Critical ? "Yes" : "No"} }
                },
                new()
                {
                    Name = "Disk Usage",
                    UsagePercentage = disk.UsagePercentage,
                    Timestamp = disk.Timestamp.ToString("G"),
                    Critical = disk.Critical,
                    Info = new()
                    {
                        {"Used Space", disk.UsedSpaceGB + " GB"},
                        {"Total Space", disk.TotalSpaceGB + " GB"},
                        {"Critical", disk.Critical ? "Yes" : "No"}
                    }
                },
                new()
                {
                    Name = "Network Usage",
                    UsagePercentage = net.UsagePercentage,
                    Timestamp = net.Timestamp.ToString("G"),
                    Critical = net.Critical,
                    Info = new()
                    {
                        {"Download", net.DownloadSpeedMbps + " Mbps"},
                        {"Upload", net.UploadSpeedMbps + " Mbps"},
                        {"Critical", net.Critical ? "Yes" : "No"}
                    }
                }
            };

            if (Tab == "system")
            {
                if (FilterCritical == "only-critical")
                    StatusCards = StatusCards.Where(c => c.Critical).ToList();
                else if (FilterCritical == "only-noncritical")
                    StatusCards = StatusCards.Where(c => !c.Critical).ToList();

                StatusCards = SortBy switch
                {
                    "Name" => SortDesc ? StatusCards.OrderByDescending(c => c.Name).ToList()
                                       : StatusCards.OrderBy(c => c.Name).ToList(),
                    "Usage" => SortDesc ? StatusCards.OrderByDescending(c => c.UsagePercentage).ToList()
                                        : StatusCards.OrderBy(c => c.UsagePercentage).ToList(),
                    "Timestamp" => SortDesc ? StatusCards.OrderByDescending(c => DateTime.Parse(c.Timestamp)).ToList()
                                            : StatusCards.OrderBy(c => DateTime.Parse(c.Timestamp)).ToList(),
                    _ => StatusCards.OrderBy(c => c.Name).ToList()
                };
            }
            else if (Tab == "device")
            {
                if (FilterCritical == "only-online")
                    DeviceCards = DeviceCards.Where(d => d.Status == "Online").ToList();
                else if (FilterCritical == "only-offline")
                    DeviceCards = DeviceCards.Where(d => d.Status == "Offline").ToList();

                DeviceCards = SortBy switch
                {
                    "DeviceId" => SortDesc ? DeviceCards.OrderByDescending(d => d.DeviceId).ToList()
                                           : DeviceCards.OrderBy(d => d.DeviceId).ToList(),
                    "Type" => SortDesc ? DeviceCards.OrderByDescending(d => d.Type).ToList()
                                       : DeviceCards.OrderBy(d => d.Type).ToList(),
                    "LastSeen" => SortDesc ? DeviceCards.OrderByDescending(d => d.LastSeen).ToList()
                                           : DeviceCards.OrderBy(d => d.LastSeen).ToList(),
                    "Location" => SortDesc ? DeviceCards.OrderByDescending(d => d.Location).ToList()
                                           : DeviceCards.OrderBy(d => d.Location).ToList(),
                    _ => DeviceCards.OrderBy(d => d.DeviceId).ToList()
                };
            }

            return Page();
        }
    }
}
