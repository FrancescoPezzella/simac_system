using DataAccessLayer.Domain;

namespace DataAccessLayer.Interfaces
{
    public interface IUserRepository
    {
        Task<AccountModel?> GetUserByUsernameAsync(string username);
        Task<string> GetRoleByUsername(string username);
        Task DeleteUserByUsernameAsync(string username);
        Task AddTwoFactorCode(string username, string code);
        Task<string> GetTwoFactorCode(string username);
        Task RemoveTwoFactorCode(string username);
        Task<bool?> TwoFactorIsEnabled(string username);
        Task<int> SystemRefreshSpeed(string username);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber);
        Task UpdateUserAsync(AccountModel user);
    }
}
