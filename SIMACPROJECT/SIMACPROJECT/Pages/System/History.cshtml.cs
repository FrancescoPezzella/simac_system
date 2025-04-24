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
            // Aplică filtrarea pe baza activității și a datei
            FilterTime = time;
            FilterActivity = activity;

            var logsQuery = _logRepository.GetAllLogsAsync().Result.AsQueryable();

            // Filtrare după timp (dacă este selectat un filtru de timp)
            if (!string.IsNullOrEmpty(time))
            {
                if (DateTime.TryParse(time, out DateTime parsedDate))
                {
                    logsQuery = logsQuery.Where(log => log.LogTime.Date == parsedDate.Date);
                }
            }

            // Filtrare după activitate (dacă este selectat un filtru de activitate)
            if (!string.IsNullOrEmpty(activity))
            {
                logsQuery = logsQuery.Where(log => log.Action.Equals(activity, StringComparison.OrdinalIgnoreCase));
            }

            // Obține logurile filtrate
            Logs = logsQuery.ToList();

            // Dacă nu există loguri, afișează un mesaj corespunzător
            if (!Logs.Any())
            {
                ViewData["NoLogsMessage"] = "No logs found for the selected filters."; // Mesajul pentru utilizator
            }
        }

    }
    }
