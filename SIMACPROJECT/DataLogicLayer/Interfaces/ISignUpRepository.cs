namespace DataAccessLayer.Interfaces
{
    public interface ISignUpRepository
    {
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneNumberExistsAsync(string email);
        Task CreateUserAsync(string username, string email, string hashedPassword, string? phoneNumber = null);

    }
}
