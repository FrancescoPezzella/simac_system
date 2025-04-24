using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace SIMACPROJECT.Pages.System
{
    public class HistoryModel : PageModel
    {
        private readonly LogRepository _logRepository;

        public List<LogModel> Logs { get; set; } = new();
        public string FilterTime { get; set; }
        public string FilterActivity { get; set; }

        public HistoryModel(LogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task OnGetAsync(string time, string activity)
        {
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
            }
        }
    }
}
