using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Enums;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class LogRepository : ILogRepository
{
    private readonly MyDbContext _dbContext;
    private readonly Random _random = new Random();

    public LogRepository(MyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Method to get all logs (use with caution for large datasets)
    public async Task<List<LogModel>> GetAllLogsAsync()
    {
        return await _dbContext.Log
            .OrderByDescending(l => l.LogTime)
            .ToListAsync();
    }

    public async Task AddLogAsync(string action, int accountId)
    {
        // Create a new Log object
        var newLog = new LogModel
        {
            Action = action,
            LogTime = DateTime.Now,
            Account_Id = accountId
        };

        _dbContext.Log.Add(newLog);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<LogModel> GenerateRandomLogAsync()
    {
        // Ignore UserLogIn enum value basically
        var logActivities = Enum.GetValues(typeof(LogActivities))
            .Cast<LogActivities>()
            .Where(e => e != LogActivities.UserLogIn)
            .ToArray();
        var randomActivity = (LogActivities)logActivities.GetValue(_random.Next(logActivities.Length));

        var log = new LogModel
        {
            Action = randomActivity.ToString(),
            LogTime = DateTime.Now,
            Account_Id = _random.Next(1, 1000) // Random user ID between 1-1000
        };

        _dbContext.Log.Add(log);
        await _dbContext.SaveChangesAsync();

        return log;
    }

    public async Task RemoveNearDuplicatesAsync(TimeSpan timeThreshold)
    {
        // Get all logs ordered by Account_Id and then by LogTime (ascending)
        var allLogs = await _dbContext.Log
            .OrderBy(l => l.Account_Id)
            .ThenBy(l => l.LogTime)
            .ToListAsync();

        var logsToRemove = new List<LogModel>();
        LogModel previousLog = null;

        foreach (var currentLog in allLogs)
        {
            if (previousLog != null &&
                currentLog.Account_Id == previousLog.Account_Id &&
                (currentLog.LogTime - previousLog.LogTime) < timeThreshold)
            {
                // Current log is a near-duplicate (same user and within time threshold)
                logsToRemove.Add(currentLog);
            }
            else
            {
                // Not a duplicate - this becomes the new reference for comparison
                previousLog = currentLog;
            }
        }

        if (logsToRemove.Any())
        {
            _dbContext.Log.RemoveRange(logsToRemove);
            await _dbContext.SaveChangesAsync();
        }
    }
}