using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly MyDbContext _dbContext;

        public RoleRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<RoleManagerModel>> GetAllUsersWithRolesQueryAsync()
        {
            return await _dbContext.RoleManager
                .Include(rm => rm.Account)
                .Include(rm => rm.Role)
                .ToListAsync();
        }

        public async Task<string> AssignRoleToUserQueryAsync(string username, int roleId, int projectId = 1)
        {
            try
            {
                var user = await _dbContext.Account
                    .FirstOrDefaultAsync(a => a.Username == username);

                if (user == null)
                    return $"User '{username}' not found.";

                var roleExists = await _dbContext.Role.AnyAsync(r => r.Id == roleId);
                if (!roleExists)
                    return $"Role with ID {roleId} not found.";

                var existingRole = await _dbContext.RoleManager
                    .FirstOrDefaultAsync(rm => rm.User_Id == user.Id && rm.Project_Id == projectId);

                if (existingRole == null)
                {
                    var newRole = new RoleManagerModel
                    {
                        User_Id = user.Id,
                        Role_Id = roleId,
                        Project_Id = projectId
                    };
                    await _dbContext.RoleManager.AddAsync(newRole);
                }
                else
                {
                    existingRole.Role_Id = roleId;
                    _dbContext.RoleManager.Update(existingRole);
                }

                await _dbContext.SaveChangesAsync();
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error assigning role: {ex.Message}";
            }
        }

        public async Task<string> RemoveRoleFromUserQueryAsync(string username, int projectId = 1)
        {
            try
            {
                var user = await _dbContext.Account
                    .FirstOrDefaultAsync(a => a.Username == username);

                if (user == null)
                    return $"User '{username}' not found. Contact Francesco.";

                var roleToRemove = await _dbContext.RoleManager
                    .FirstOrDefaultAsync(rm => rm.User_Id == user.Id && rm.Project_Id == projectId);

                if (roleToRemove != null)
                {
                    _dbContext.RoleManager.Remove(roleToRemove);
                    await _dbContext.SaveChangesAsync();
                }

                await _dbContext.SaveChangesAsync();
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error assigning role: {ex.Message}";
            }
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
