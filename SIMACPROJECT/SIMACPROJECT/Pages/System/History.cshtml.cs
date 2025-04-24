using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class HistoryModel : PageModel
    {
        private readonly LogRepository _logRepository;
        private readonly UserService _userService;

        public List<LogModel> Logs { get; set; } = new();

        public HistoryModel(LogRepository logRepository, UserService userService)
        {
            _logRepository = logRepository;
            _userService = userService;
        }
        
        public async Task<IActionResult> OnGetAsync()
        {
            Logs = await _logRepository.GetAllLogsAsync();

            if (!Logs.Any())
            {
                await _logRepository.AddLogAsync("Maintanence", 1);
                await _logRepository.AddLogAsync("Repair", 2);
                await _logRepository.AddLogAsync("Update", 3); 
                await _logRepository.AddLogAsync("Upgrade", 4);
                await _logRepository.AddLogAsync("User 5 Logged in", 5); 
                await _logRepository.AddLogAsync("User 6 logged out", 6);

                Logs = await _logRepository.GetAllLogsAsync();
            }

            var username = User.Identity?.Name;

            var role = await _userService.GetRoleFromUsernameAsync(username);
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToPage("/Index");
            }
            
            return Page();
        }
    }
}