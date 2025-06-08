using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Models.ViewModels;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace SIMACPROJECT.Pages.WebSystem
{
    public class Status : PageModel
    {
        private readonly ISystemMetricsProvider _metrics;
        private UserService _userService;
        private PagePermissionService _permissionService;
        private readonly DeviceStatusService _deviceService;

        private readonly IStringLocalizer<Status> _localizer;

        public List<SystemStatusCardViewModel> StatusCards { get; set; } = new();
        public List<DeviceStatusCardViewModel> DeviceCards { get; set; } = new();

        [BindProperty(SupportsGet = true)] public string? Tab { get; set; } = "system";
        [BindProperty(SupportsGet = true)] public string? SystemFilter { get; set; }
        [BindProperty(SupportsGet = true)] public string? DeviceFilter { get; set; }

        public int SystemRefreshSpeed { get; private set; } = -1;

        public string PageTitle;
        public string SystemCategory;
        public string DevicesCategory;
        public string AllCategory;
        public string Online;
        public string Offline;
        public string DeviceId;
        public string DeviceType;
        public string DeviceStatus;
        public string LastSeen;
        public string DeviceLocation;
        public string DeviceDetails;
        public string Maintenance;
        public string CriticalCategory;
        public string NonCriticalCategory;
        public string Metric;
        public string Usage;
        public string Timestamp;
        public string Details;
        public string Warning;
        public string OK;

        public Status(
            ISystemMetricsProvider metrics,
            UserService userService,
            PagePermissionService permissionService,
            DeviceStatusService deviceService,
            IStringLocalizer<Status> localizer)
        {
            _metrics = metrics;
            _userService = userService;
            _permissionService = permissionService;
            _deviceService = deviceService;
            _localizer = localizer;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            PageTitle = _localizer["PageTitle"];
            SystemCategory = _localizer["SystemCategory"];
            DevicesCategory = _localizer["DevicesCategory"];
            DeviceId = _localizer["DeviceId"];
            DeviceType = _localizer["DeviceType"];
            DeviceStatus = _localizer["DeviceStatus"];
            LastSeen = _localizer["LastSeen"];
            DeviceLocation = _localizer["DeviceLocation"];
            DeviceDetails = _localizer["DeviceDetails"];
            Online = _localizer["Online"];
            Offline = _localizer["Offline"];
            Maintenance = _localizer["Maintenance"];
            AllCategory = _localizer["AllCategory"];
            CriticalCategory = _localizer["CriticalCategory"];
            NonCriticalCategory = _localizer["NonCriticalCategory"];
            Metric = _localizer["Metric"];
            Usage = _localizer["Usage"];
            Timestamp = _localizer["Timestamp"];
            Details = _localizer["Details"];
            Warning = _localizer["Warning"];
            OK = _localizer["OK"];

            // Role permission feature
            var username = User.Identity?.Name;

            var resultTwo = await _permissionService.GetRolePermissionsAsync(username);

            if (!resultTwo.HasStatusPageAccess)
            {
                return RedirectToPage("/Index");
            }

            StatusCards = await LoadSystemMetricsAsync();
            DeviceCards = await _deviceService.GetDeviceStatusesAsync();

            if (Tab == "system")
            {
                if (SystemFilter == "only-critical")
                    StatusCards = StatusCards.Where(c => c.Critical).ToList();
                else if (SystemFilter == "only-noncritical")
                    StatusCards = StatusCards.Where(c => !c.Critical).ToList();
            }
            else if (Tab == "device")
            {
                if (DeviceFilter == "only-online")
                    DeviceCards = DeviceCards.Where(d => d.Status == "Online").ToList();
                else if (DeviceFilter == "only-offline")
                    DeviceCards = DeviceCards.Where(d => d.Status == "Offline").ToList();
            }

            SystemRefreshSpeed = await _userService.SystemRefreshSpeed(username);

            return Page();
        }

        public async Task<IActionResult> OnGetUpdatedSystemTableDataAsync()
        {
            var statusCards = await LoadSystemMetricsAsync();
            return Partial("_StatusTablePartial", statusCards);
        }

        public async Task<IActionResult> OnGetUpdatedDeviceTableDataAsync()
        {
            var deviceCards = await _deviceService.GetDeviceStatusesAsync();
            return Partial("_DeviceTablePartial", deviceCards);
        }


        private async Task<List<SystemStatusCardViewModel>> LoadSystemMetricsAsync()
        {
            var cpu = await _metrics.GetCpuUsageAsync() ?? new();
            var mem = await _metrics.GetMemoryUsageAsync() ?? new();
            var disk = await _metrics.GetDiskUsageAsync() ?? new();
            var net = await _metrics.GetNetworkUsageAsync() ?? new();

            return new List<SystemStatusCardViewModel>
            {
                new()
                {
                    Name = "CPU Usage",
                    UsagePercentage = cpu.UsagePercentage,
                    Timestamp = cpu.Timestamp.ToString("G"),
                    Critical = cpu.Critical,
                    Info = new()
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
                    Info = new()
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
                    Info = new()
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
                    Info = new()
                    {
                        { "Download", net.DownloadSpeedMbps + " Mbps" },
                        { "Upload", net.UploadSpeedMbps + " Mbps" },
                        { "Critical", net.Critical ? "Yes" : "No" }
                    }
                }
            };
        }
    }
}
