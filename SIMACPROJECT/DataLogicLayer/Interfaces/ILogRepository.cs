using DataAccessLayer.Domain;

namespace DataAccessLayer.Interfaces
{
    public interface ILogRepository
    {
        Task<List<LogModel>> GetAllLogsAsync();
        Task AddLogAsync(string action, int accountId);
        Task RemoveNearDuplicatesAsync(TimeSpan timeThreshold);
    }
}
