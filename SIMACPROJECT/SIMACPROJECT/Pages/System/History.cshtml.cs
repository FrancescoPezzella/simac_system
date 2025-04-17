using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class HistoryModel : PageModel
    {
        private readonly LogRepository _logRepository;

        public List<LogModel> Logs { get; set; } = new();

        public HistoryModel(LogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task OnGetAsync()
        {
            // Check if logs exist in the database
            Logs = await _logRepository.GetAllLogsAsync();

            // If no logs exist, add four default logs to the database
            if (!Logs.Any())
            {
                await _logRepository.AddLogAsync("Maintanence", 1);
                await _logRepository.AddLogAsync("Repair", 2);
                await _logRepository.AddLogAsync("Update", 3); 
                await _logRepository.AddLogAsync("Upgrade", 4);
                await _logRepository.AddLogAsync("User 5 Logged in", 5); 
                await _logRepository.AddLogAsync("User 6 logged out", 6);

                // Reload logs to update the list after adding
                Logs = await _logRepository.GetAllLogsAsync();
            }
        }
    }
}