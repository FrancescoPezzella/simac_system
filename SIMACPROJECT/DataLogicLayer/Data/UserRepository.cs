using DataAccessLayer.Domain;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DataAccessLayer.Data
{
    public class UserRepository
    {
        private readonly MyDbContext _context;

        public UserRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<AppUserModel?> GetUserByUsernameAsync(string username)
        {
            return await _context.AppUser.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task UpdateUserAsync(AppUserModel user)
        {
            _context.AppUser.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
