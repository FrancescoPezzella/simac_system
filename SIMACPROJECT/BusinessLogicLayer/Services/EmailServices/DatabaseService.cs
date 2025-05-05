using BusinessLogicLayer.Services.EmailServices;
using Microsoft.Data.SqlClient;

public class DatabaseService : IDatabaseService
{
    private readonly string _connectionString;
    private readonly EmailRepository _emailRepository;

    public DatabaseService(string connectionString, EmailRepository emailRepository)
    {
        _connectionString = connectionString;
        _emailRepository = emailRepository;
    }

    public async Task<List<string>> GetAllUserEmailsAsync()
    {
        var emails = new List<string>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var command = new SqlCommand("SELECT Email FROM Account", connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            emails.Add(reader.GetString(0));
        }

        return emails;
    }

    public Task<List<string>> GetAllUsernamesAsync()
    {
        return _emailRepository.GetAllUsernamesAsync();
    }

    public Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames)
    {
        return _emailRepository.GetEmailsByUsernamesAsync(usernames);
    }
}
