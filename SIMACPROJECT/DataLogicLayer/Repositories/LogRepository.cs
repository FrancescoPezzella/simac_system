using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class LogRepository
{
    private readonly MyDbContext _context;

    public LogRepository(MyDbContext context)
    {
        _context = context;
    }

    // Method to get all logs (use with caution for large datasets)
    public async Task<List<LogModel>> GetAllLogsAsync()
    {
        return await _context.Log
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

        // Add the log to the DbSet
        _context.Log.Add(newLog);

        await _context.SaveChangesAsync();
    }

}