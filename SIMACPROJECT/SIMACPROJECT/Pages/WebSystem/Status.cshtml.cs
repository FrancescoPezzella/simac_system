using BusinessLogicLayer.Models.ViewModels;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class Status : PageModel
    {
        private readonly CpuUsageService _cpuService;
        private readonly MemoryUsageService _memoryService;
        private readonly DiskUsageService _diskService;
        private readonly NetworkUsageService _networkService;
        private readonly UserService _userService;

        public List<SystemStatusCardViewModel> StatusCards { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }

        [BindProperty(SupportsGet = true)] public string? FilterCritical { get; set; }
        public int SystemRefreshSpeed { get; private set; } = -1;

        public Status(
            CpuUsageService cpuService,
            MemoryUsageService memoryService,
            DiskUsageService diskService,
            NetworkUsageService networkService,
            UserService userService)
        {
            _cpuService = cpuService;
            _memoryService = memoryService;
            _diskService = diskService;
            _networkService = networkService;
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var username = User.Identity?.Name;
            var role = await _userService.GetRoleFromUsernameAsync(username);
            if (string.IsNullOrEmpty(role)) return RedirectToPage("/Index");

            var cpu = await _cpuService.GetCpuUsageAsync();
            var mem = await _memoryService.GetMemoryUsageAsync();
            var disk = await _diskService.GetDiskUsageAsync();
            var net = await _networkService.GetNetworkUsageAsync();

            StatusCards = new List<SystemStatusCardViewModel>
            {
                new()
                {
                    Name = "CPU Usage",
                    UsagePercentage = cpu.UsagePercentage,
                    Timestamp = cpu.Timestamp.ToString("G"),
                    Critical = cpu.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Cores", cpu.Cores.ToString() },
                        { "Critical", cpu.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Memory Usage",
                    UsagePercentage = mem.UsagePercentage,
                    Timestamp = mem.Timestamp.ToString("G"),
                    Critical = mem.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Total Memory", mem.TotalMemoryGB + " GB" },
                        { "Critical", mem.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Disk Usage",
                    UsagePercentage = disk.UsagePercentage,
                    Timestamp = disk.Timestamp.ToString("G"),
                    Critical = disk.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Used Space", disk.UsedSpaceGB + " GB" },
                        { "Total Space", disk.TotalSpaceGB + " GB" },
                        { "Critical", disk.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Network Usage",
                    UsagePercentage = net.UsagePercentage,
                    Timestamp = net.Timestamp.ToString("G"),
                    Critical = net.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Download", net.DownloadSpeedMbps + " Mbps" },
                        { "Upload", net.UploadSpeedMbps + " Mbps" },
                        { "Critical", net.Critical ? "Yes" : "No" }
                    }
                }
            };

            // Filter by Critical
            if (FilterCritical == "only-critical")
                StatusCards = StatusCards.Where(c => c.Critical).ToList();
            else if (FilterCritical == "only-noncritical")
                StatusCards = StatusCards.Where(c => !c.Critical).ToList();

            // Sort Alphabetically
            if (SortOrder == "desc")
                StatusCards = StatusCards.OrderByDescending(c => c.Name).ToList();
            else
                StatusCards = StatusCards.OrderBy(c => c.Name).ToList();

            SystemRefreshSpeed = await _userService.SystemRefreshSpeed(User.Identity.Name);

            return Page();
        }

        public async Task<IActionResult> OnGetUpdatedTableDataAsync()
        {
            var cpu = await _cpuService.GetCpuUsageAsync();
            var mem = await _memoryService.GetMemoryUsageAsync();
            var disk = await _diskService.GetDiskUsageAsync();
            var net = await _networkService.GetNetworkUsageAsync();

            var statusCards = new List<SystemStatusCardViewModel>
            {
                new()
                {
                    Name = "CPU Usage",
                    UsagePercentage = cpu.UsagePercentage,
                    Timestamp = cpu.Timestamp.ToString("G"),
                    Critical = cpu.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Cores", cpu.Cores.ToString() },
                        { "Critical", cpu.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Memory Usage",
                    UsagePercentage = mem.UsagePercentage,
                    Timestamp = mem.Timestamp.ToString("G"),
                    Critical = mem.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Total Memory", mem.TotalMemoryGB + " GB" },
                        { "Critical", mem.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Disk Usage",
                    UsagePercentage = disk.UsagePercentage,
                    Timestamp = disk.Timestamp.ToString("G"),
                    Critical = disk.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Used Space", disk.UsedSpaceGB + " GB" },
                        { "Total Space", disk.TotalSpaceGB + " GB" },
                        { "Critical", disk.Critical ? "Yes" : "No" }
                    }
                },
                new()
                {
                    Name = "Network Usage",
                    UsagePercentage = net.UsagePercentage,
                    Timestamp = net.Timestamp.ToString("G"),
                    Critical = net.Critical,
                    Info = new Dictionary<string, string>
                    {
                        { "Download", net.DownloadSpeedMbps + " Mbps" },
                        { "Upload", net.UploadSpeedMbps + " Mbps" },
                        { "Critical", net.Critical ? "Yes" : "No" }
                    }
                }
            };

            return Partial("_StatusTablePartial", statusCards);
        }
    }
}
