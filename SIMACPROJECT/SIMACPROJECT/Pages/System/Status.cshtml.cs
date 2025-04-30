using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Pages.System
{
    public class Status : PageModel
    {
        private readonly CpuUsageService _cpuService;
        private readonly MemoryUsageService _memoryService;
        private readonly DiskUsageService _diskService;
        private readonly NetworkUsageService _networkService;
        private readonly UserService _userService;

        public CpuUsageViewModel CpuData { get; set; }
        public MemoryUsageViewModel MemoryData { get; set; }
        public DiskUsageViewModel DiskData { get; set; }
        public NetworkUsageViewModel NetworkData { get; set; }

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
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToPage("/Index");
            }

            // API Stub Data Fetch
            CpuData = await _cpuService.GetCpuUsageAsync();
            MemoryData = await _memoryService.GetMemoryUsageAsync();
            DiskData = await _diskService.GetDiskUsageAsync();
            NetworkData = await _networkService.GetNetworkUsageAsync();

            return Page();
        }
    }
}
