namespace BusinessLogicLayer.Services.EmailServices
using BusinessLogicLayer.Services.EmailServices;
using Microsoft.Data.SqlClient;

public class DatabaseService : IDatabaseService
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

        return emails;
    }
}
