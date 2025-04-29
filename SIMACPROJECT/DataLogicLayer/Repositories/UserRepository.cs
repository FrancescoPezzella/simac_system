using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using Microsoft.EntityFrameworkCore;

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

        public async Task UpdateUserAsync(AccountModel user)
        {
            _context.Account.Update(user);
            await _context.SaveChangesAsync();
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

    }
}
