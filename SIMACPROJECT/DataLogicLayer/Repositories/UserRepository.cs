using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class UserRepository : IUserRepository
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
            var user = await _context.Account
                .FirstOrDefaultAsync(u => u.Username.Equals(username));

            if (user != null)
            {
                var roleManager = await _context.RoleManager
                    .Where(rm => rm.User_Id == user.Id)
                    .ToListAsync();

                // Remove the role selected to avoid Foreign Key conflict
                _context.RoleManager.RemoveRange(roleManager);

                // Remove user
                _context.Account.Remove(user);

                await _context.SaveChangesAsync();
            }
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

        public async Task<int> SystemRefreshSpeed(string username)
        {
            var user = await _context.Account.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                return -1;
            }

            return user.SystemRefreshSpeed;
        }

    }
}
