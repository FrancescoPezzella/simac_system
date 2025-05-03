using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLogicLayer;
using BusinessLogicLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Pages.SystemPages;

public class Status : PageModel
{
    private readonly CpuUsageService _cpuService;
    private readonly StatusMockDataService _statusMockDataService;
    private readonly UserService _userService;
    public List<StatusMockData> StatusMockData { get; set; }

    public CpuUsageViewModel CpuData { get; set; }

    public Status(CpuUsageService cpuService, StatusMockDataService statusMockDataService, UserService userService)
    {
        _cpuService = cpuService;
        _statusMockDataService = statusMockDataService;
        StatusMockData = new List<StatusMockData>();
        _userService = userService;
    }

    public async Task<IActionResult> OnGetAsync()
    { 
        CpuData = await _cpuService.GetCpuUsageAsync();
        StatusMockData = _statusMockDataService.GetStatusMockData();

        var username = User.Identity?.Name;

        var role = await _userService.GetRoleFromUsernameAsync(username);
        if (string.IsNullOrEmpty(role))
        {
            return RedirectToPage("/Index");
        }
        
        return Page();
    }

    public IActionResult OnPostSort(string sortType, string parameter)
    {
        // Always start with full data
        StatusMockData = _statusMockDataService.GetStatusMockData() ?? new List<StatusMockData>();

        // Sort only if there is data
        if (StatusMockData.Any())
        {
            if (sortType == "usage")
            {
                StatusMockData = _statusMockDataService.SortUsage(parameter) ?? new List<StatusMockData>();
            }
            else
            {
                StatusMockData = _statusMockDataService.SortAlphabetically(parameter) ?? new List<StatusMockData>();
            }
        }

        CpuData = _cpuService.GetCpuUsageAsync().Result;
        return Page();
    }
}