using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class HistoryService
    {
        private readonly ILogRepository _logRepository;
        private readonly TimeSpan _duplicateThreshold = TimeSpan.FromMinutes(10);

        public HistoryService(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task<List<LogModel>> GetFilteredLogsAsync(string time, string activity)
        {
            // Clear out the Logs Table from extensive LogIn logs
            await _logRepository.RemoveNearDuplicatesAsync(_duplicateThreshold);

            var allLogs = await _logRepository.GetAllLogsAsync();
            var logsQuery = allLogs.AsQueryable();

            if (!string.IsNullOrEmpty(time))
            {
                if (DateTime.TryParse(time, out DateTime parsedDate))
                {
                    logsQuery = logsQuery.Where(log => log.LogTime.Date == parsedDate.Date);
                }
            }

            if (!string.IsNullOrEmpty(activity) &&
                !activity.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                // SPECIAL case for UserLogIn enum value
                if (activity.Equals("UserLogIn", StringComparison.OrdinalIgnoreCase))
                {
                    logsQuery = logsQuery.Where(log =>
                        log.Action.Contains("logged", StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    logsQuery = logsQuery.Where(log =>
                        log.Action.Equals(activity, StringComparison.OrdinalIgnoreCase));
                }
            }

            return logsQuery.ToList();
        }

        public async Task AddNewLogAsync(string action, int accountId)
        {
            await _logRepository.AddLogAsync(action, accountId);
        }
    }
}
