using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

public class EmailRepository
{
    private readonly MyDbContext _dbContext;

    public EmailRepository(MyDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<string>> GetAllUserEmailsAsync()
    {
        return await _dbContext.Account
            .Select(a => a.Email)
            .ToListAsync();
    }

    public async Task<List<string>> GetAllUsernamesAsync()
    {
        return await _dbContext.Account
            .Select(a => a.Username)
            .ToListAsync();
    }

    public async Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
    {
        return await _dbContext.Account
            .Where(a => usernames.Contains(a.Username))
            .Select(a => a.Email)
            .ToListAsync();
    }
}