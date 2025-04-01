using System.Data.SqlClient;
using Dapper;
using Microsoft.Data.SqlClient;

namespace SIMACPROJECT.EmailSystem
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<List<string>> GetSubscribedUsersAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var emails = await connection.QueryAsync<string>(
                "SELECT Email FROM Users WHERE IsSubscribed = 1");
            return emails.ToList();
        }
    }
}
