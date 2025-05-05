using DataAccessLayer.Domain;

public interface IDatabaseService
{
    Task<List<string>> GetAllUserEmailsAsync();
    Task<List<string>> GetAllUsernamesAsync();
    Task<List<string>> GetAllRoleNamesAsync();
    Task<List<string>> GetEmailsByUsernamesAsync(List<string> usernames);
    Task<List<RoleManagerModel>> GetAllUsernamesWithRolesAsync();
}
