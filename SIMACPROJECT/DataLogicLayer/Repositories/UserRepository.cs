using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;
using System.Data.Common;



namespace DataAccessLayer.Repositories
{
    public class UserRepository
    {
        private readonly MyDbContext _context;

        public UserRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<AccountModel?> GetUserByUsernameAsync(string username)
        {
            return await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return false;

            return await _context.Account.AnyAsync(p => p.PhoneNumber == phoneNumber);
        }

        public async Task<string> GetRoleByUsername(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return null;

            var roleName = await _context.RoleManager
                .Where(rm => rm.User_Id == user.Id)
                .Join(_context.Role,
                      rm => rm.Role_Id,
                      r => r.Id,
                      (rm, r) => r.Name)
                .FirstOrDefaultAsync();

            return roleName ?? string.Empty;
        }

        public async Task UpdateUserAsync(AccountModel user)
        {
            _context.Account.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserByUsernameAsync(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username.Equals(username));
            if (user != null)
            {
                _context.Account.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<string>> GetAllUserEmailsAsync()
        {
            return await _context.Account
                .Where(a => a.Email != null)
                .Select(a => a.Email!)
                .ToListAsync();
        }

        public async Task<List<string>> GetAllUsernamesAsync()
        {
            return await _context.Account
                .Select(a => a.Username)
                .ToListAsync();
        }

        public async Task AddTwoFactorCode(string username, string code)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
            {
                user.TwoFactorCode = code;
                _context.Account.Update(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string?> GetTwoFactorCode(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
            return user?.TwoFactorCode;
        }

        public async Task RemoveTwoFactorCode(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
            {
                user.TwoFactorCode = null;
                _context.Account.Update(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool?> TwoFactorIsEnabled(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                return false;

            return user.TwoFactorAuthentification;
        }


        public async Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
        {
            return await _context.Account
                .Where(a => usernames.Contains(a.Username))
                .Select(a => a.Email!)
                .ToListAsync();
        }

        public async Task<List<string>> GetAllRoleNamesAsync()
        {
            return await _context.Role
                .Select(r => r.Name)
                .ToListAsync();
        }

        public async Task<List<RoleManagerModel>> GetAllUsersWithRolesAsync()
        {
            var connection = (DbConnection)_context.Database.GetDbConnection();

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
            CASE R.Name
                WHEN 'Administrator' THEN 1
                WHEN 'SimacAdministrator' THEN 2
                WHEN 'Developer' THEN 3
                WHEN 'Reporter' THEN 4
                ELSE 99
            END,
            A.Username";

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


    }
}
