using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLogicLayer;
using BusinessLogicLayer.Models;

namespace SIMACPROJECT.Pages.System;

public class Status : PageModel
{
    private readonly CpuUsageService _cpuService;
    private readonly StatusMockDataService _statusMockDataService;
    public List<StatusMockData> StatusMockData { get; set; }

    public CpuUsageViewModel CpuData { get; set; }

    public Status(CpuUsageService cpuService, StatusMockDataService statusMockDataService)
    {
        _cpuService = cpuService;
        _statusMockDataService = statusMockDataService;
    }

    // public void OnGet()
    // {
    //     StatusMockData = _statusMockDataService.GetStatusMockData();
    // }

    public async Task OnGetAsync()
    {
        CpuData = await _cpuService.GetCpuUsageAsync();
        StatusMockData = _statusMockDataService.GetStatusMockData();
    }
}