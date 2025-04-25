using BusinessLogicLayer.Services;
using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace SIMACPROJECT.Pages.System
{
    public class HistoryModel : PageModel
    {
        private readonly LogRepository _logRepository;
        private readonly UserService _userService;

        public List<LogModel> Logs { get; set; } = new();
        public string FilterTime { get; set; }
        public string FilterActivity { get; set; }

        public HistoryModel(LogRepository logRepository, UserService userService)
        {
            _logRepository = logRepository;
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync(string time, string activity)
        {
            Logs = await _logRepository.GetAllLogsAsync();
            FilterTime = time;
            FilterActivity = activity;

            var logsQuery = _logRepository.GetAllLogsAsync().Result.AsQueryable();

            if (!string.IsNullOrEmpty(time))
            {
                if (DateTime.TryParse(time, out DateTime parsedDate))
                {
                    logsQuery = logsQuery.Where(log => log.LogTime.Date == parsedDate.Date);
                }
            }

            // Filter by the activity
            if (!string.IsNullOrEmpty(activity))
            {
                logsQuery = logsQuery.Where(log => log.Action.Equals(activity, StringComparison.OrdinalIgnoreCase));
            }

            Logs = logsQuery.ToList();

            if (!Logs.Any())
            {
                await _logRepository.AddLogAsync("Maintanence", 1);
                await _logRepository.AddLogAsync("Repair", 2);
                await _logRepository.AddLogAsync("Update", 3);
                await _logRepository.AddLogAsync("Upgrade", 4);
                await _logRepository.AddLogAsync("User 5 Logged in", 5);
                await _logRepository.AddLogAsync("User 6 logged out", 6);

                Logs = await _logRepository.GetAllLogsAsync();
                ViewData["NoLogsMessage"] = "No logs found for the selected filters.";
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
