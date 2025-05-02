using BusinessLogicLayer.Services.EmailServices;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;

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
                "SELECT Email FROM Account WHERE Email IS NOT NULL");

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

        public async Task<List<UserWithRole>> GetAllUsernamesWithRolesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
        SELECT A.Username, R.Name AS Role
        FROM Account A
        JOIN RoleManager RM ON A.Id = RM.User_Id
        JOIN Role R ON RM.Role_Id = R.Id
        WHERE A.Email IS NOT NULL
        ORDER BY 
            CASE R.Name
                WHEN 'Administrator' THEN 1
                WHEN 'SimacAdministrator' THEN 2
                WHEN 'Developer' THEN 3
                WHEN 'Reporter' THEN 4
                ELSE 99
            END,
            A.Username";

            var result = await connection.QueryAsync<UserWithRole>(sql);
            return result.ToList();
        }


    }

    public class UserWithRole
    {
        public string Username { get; set; }
        public string Role { get; set; }
    }
}