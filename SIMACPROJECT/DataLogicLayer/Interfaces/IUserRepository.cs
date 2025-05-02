using DataAccessLayer.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTesting
{
    public interface IUserRepository
    {
        Task<AccountModel?> GetUserByUsernameAsync(string username);
        Task UpdateUserAsync(AccountModel user);
    }
}
