using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IUserRoleRepository
    {
        Task<List<string>> GetUserRolesAsync(string username);
        Task<bool> IsUserInRoleAsync(string username, string roleName);
    }
}
