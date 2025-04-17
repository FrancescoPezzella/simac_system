using BusinessLogicLayer.Models.DTOs;
using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System;

public class Status_System : PageModel
{
    private readonly CpuUsageService _cpuService;

    public CpuUsageViewModel CpuData { get; set; }

    public Status_System(CpuUsageService cpuService)
    {
        _cpuService = cpuService;
    }

    public async Task OnGetAsync()
    {
        CpuData = await _cpuService.GetCpuUsageAsync();
    }
}