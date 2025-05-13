using DataAccessLayer.Data;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class UserRoleRepository: IUserRoleRepository
    {
        private readonly MyDbContext _dbContext;

        public UserRoleRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<string>> GetUserRolesAsync(string username)
        {
            var user = await _dbContext.Account
                .FirstOrDefaultAsync(a => a.Username == username);

            if (user == null) return new List<string>();

            return await _dbContext.RoleManager
                .Include(rm => rm.Role)
                .Where(rm => rm.User_Id == user.Id)
                .Select(rm => rm.Role.Name)
                .ToListAsync();
        }

        public async Task<bool> IsUserInRoleAsync(string username, string roleName)
        {
            var user = await _dbContext.Account
                .FirstOrDefaultAsync(a => a.Username == username);

            if (user == null) return false;

            return await _dbContext.RoleManager
                .Include(rm => rm.Role)
                .AnyAsync(rm =>
                    rm.User_Id == user.Id &&
                    rm.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
