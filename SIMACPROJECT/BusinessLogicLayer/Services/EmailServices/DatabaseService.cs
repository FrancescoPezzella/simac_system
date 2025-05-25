using DataAccessLayer.Domain;

namespace BusinessLogicLayer.Services.EmailServices
{
    public class DatabaseService
    {
        private readonly EmailRepository _emailRepository;

        public DatabaseService(EmailRepository emailRepository)
        {
            _emailRepository = emailRepository;
        }

        public Task<List<string>> GetAllUserEmailsAsync()
        {
            return _emailRepository.GetAllUserEmailsAsync();
        }

        public Task<List<string>> GetAllUsernamesAsync()
        {
            return _emailRepository.GetAllUsernamesAsync();
        }

        public Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
        {
            return _emailRepository.GetEmailsByUsernamesAsync(usernames);
        }
        public Task<List<string>> GetAllRoleNamesAsync()
        {
            return _emailRepository.GetAllRoleNamesAsync();
        }

        public Task<List<RoleManagerModel>> GetAllUsernamesWithRolesAsync()
        {
            return _emailRepository.GetAllUsersWithRolesAsync();
        }
        public Task<List<string>> GetUsernamesByRoleAsync(string roleName)
        {
            return _emailRepository.GetUsernamesByRoleAsync(roleName);
        }

    }
}