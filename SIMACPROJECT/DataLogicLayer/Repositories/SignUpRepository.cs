using DataAccessLayer.Data;
using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class SignUpRepository : ISignUpRepository
    {
        private readonly MyDbContext _dbContext;

        public SignUpRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _dbContext.Account.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbContext.Account.AnyAsync(e => e.Email == email);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return false;

            return await _dbContext.Account.AnyAsync(p => p.PhoneNumber == phoneNumber);
        }

        public async Task CreateUserAsync(string username, string email, string hashedPassword, string? phoneNumber = null)
        {
            var user = new AccountModel
            {
                Username = username,
                Email = email,
                Password = hashedPassword,
                PhoneNumber = phoneNumber
            };

            await _dbContext.Account.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}
