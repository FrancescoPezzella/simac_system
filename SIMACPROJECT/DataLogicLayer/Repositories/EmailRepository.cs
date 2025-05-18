using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data.Common;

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
    public async Task<List<string>> GetAllRoleNamesAsync()
    {
        return await _dbContext.Role
            .Select(r => r.Name)
            .ToListAsync();
    }

    public async Task<List<RoleManagerModel>> GetAllUsersWithRolesAsync()
    {
        var connection = _dbContext.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        const string sql = @"
        SELECT 
            RM.User_Id, RM.Project_Id, RM.Role_Id,
            A.Id, A.Username, A.Email,
            R.Id, R.Name
        FROM RoleManager RM
        JOIN Account A ON A.Id = RM.User_Id
        JOIN Role R ON R.Id = RM.Role_Id
        WHERE A.Email IS NOT NULL
        ORDER BY 
            R.Id,
            A.Username
        ";

        var result = await connection.QueryAsync<RoleManagerModel, AccountModel, RoleModel, RoleManagerModel>(
            sql,
            (rm, account, role) =>
            {
                rm.Account = account;
                rm.Role = role;
                return rm;
            },
            splitOn: "Id,Id"
        );

        return result.ToList();
    }
    public async Task<List<string>> GetUsernamesByRoleAsync(string roleName)
    {
        var connection = _dbContext.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        const string sql = @"
        SELECT A.Username
        FROM RoleManager RM
        JOIN Account A ON A.Id = RM.User_Id
        JOIN Role R ON R.Id = RM.Role_Id
        WHERE R.Name = @RoleName
        ";

        var result = await connection.QueryAsync<string>(sql, new { RoleName = roleName });
        return result.ToList();
    }

}