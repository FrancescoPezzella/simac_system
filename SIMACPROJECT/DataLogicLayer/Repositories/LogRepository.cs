using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class LogRepository : ILogRepository
{
    private readonly MyDbContext _dbContext;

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

}