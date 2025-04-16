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
    }
}
