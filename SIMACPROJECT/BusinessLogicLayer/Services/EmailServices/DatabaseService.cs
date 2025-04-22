using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace BusinessLogicLayer.Services.EmailServices
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MyDbContext");
        }

        public async Task<List<string>> GetAllUserEmailsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var emails = await connection.QueryAsync<string>(
                "SELECT Email FROM Account");
            //Debug.WriteLine(emails.ToList()[0]);
            return emails.ToList();
        }
        
        public async Task<List<string>> GetAllUsernamesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var usernames = await connection.QueryAsync<string>(
                "SELECT Username FROM Account");
            return usernames.ToList();
        }
        
        public async Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var emails = await connection.QueryAsync<string>(
                "SELECT Email FROM Account WHERE Username IN @Usernames",
                new { Usernames = usernames });

            return emails.ToList();
        }
    }
}