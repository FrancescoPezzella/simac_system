using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;
using System.Threading.Tasks;
using UnitTesting;

namespace BusinessLogicLayer.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AccountModel?> GetUserProfileAsync(string username)
        {
            return await _userRepository.GetUserByUsernameAsync(username);
        }
    }
}
