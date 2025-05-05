using DataAccessLayer.Domain;
using DataAccessLayer.Repositories;

namespace BusinessLogicLayer.Services.EmailServices
{
    public class DatabaseService : IDatabaseService
    {
        private readonly UserRepository _userRepository;

        public DatabaseService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Task<List<string>> GetAllUserEmailsAsync()
        {
            return _userRepository.GetAllUserEmailsAsync();
        }

        public Task<List<string>> GetAllUsernamesAsync()
        {
            return _userRepository.GetAllUsernamesAsync();
        }

        public Task<List<string>> GetAllRoleNamesAsync()
        {
            return _userRepository.GetAllRoleNamesAsync();
        }

        public Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
        {
            return _userRepository.GetEmailsByUsernamesAsync(usernames);
        }

        public Task<List<RoleManagerModel>> GetAllUsernamesWithRolesAsync()
        {
            return _userRepository.GetAllUsersWithRolesAsync();
        }
    }
}
