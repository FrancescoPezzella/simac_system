using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Exceptions;
using DataAccessLayer.Interfaces;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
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

        public async Task<bool> DoesRoleExistAsync(string role)
        {
            try
            {
                var roleExists = await _dbContext.Role.AnyAsync(r => r.Name == role);

                if (roleExists)
                {
                    return true;
                }

                return false;
            }
            catch (SqlException ex)
            {
                throw new RepositoryException("Failed to check if role exists", ex, isRecoverable: true);
            }
        }

        public async Task<List<RoleModel>> GetAllRolesQueryAsync()
        {
            try
            {
                return await _dbContext.Role
                    .ToListAsync();
            }
            catch (SqlException ex)
            {
                throw new RepositoryException("Failed to retrieve all roles", ex, isRecoverable: true);
            }
        }

        public async Task<List<RoleManagerModel>> GetAllUsersWithRolesQueryAsync()
        {
            try
            {
                return await _dbContext.RoleManager
                    .Include(rm => rm.Account)
                    .Include(rm => rm.Role)
                    .ToListAsync();
            }
            catch (SqlException ex)
            {
                throw new RepositoryException("Failed to retrieve all roles assigned to users", ex, isRecoverable: true);
            }
        }

        public async Task<RoleModel> GetRolePermissions(string role)
        {
            try
            {
                return await _dbContext.Role
                    .FirstOrDefaultAsync(r => r.Name == role);
            }
            catch (SqlException ex)
            {
                throw new RepositoryException("Failed to retrieve the permissions assigned to a role", ex, isRecoverable: true);
            }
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
                    if (existingRole.Role_Id == 1)
                    {
                        return $"You may not remove an Administrator's role.";
                    }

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

        public async Task CreateRoleAsync(RoleModel roleDTO)
        {
            try
            {
                await _dbContext.Role.AddAsync(roleDTO);
                await _dbContext.SaveChangesAsync();
            }
            catch (SqlException ex)
            {
                throw new RepositoryException("Failed to create a new role", ex, isRecoverable: true);
            }
        }
    }
}
