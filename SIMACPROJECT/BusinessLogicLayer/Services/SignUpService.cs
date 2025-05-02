using BusinessLogicLayer.Models;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class SignUpService
    {
        private readonly ISignUpRepository _userRepository;

        public SignUpService(ISignUpRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<string> CreateAccountAsync(AddAccount userRequest)
        {
            try
            {
                if (await _userRepository.UsernameExistsAsync(userRequest.Username))
                    return "This username already exists.";

                if (await _userRepository.EmailExistsAsync(userRequest.Email))
                    return "This email is already in use.";

                if (!string.IsNullOrEmpty(userRequest.PhoneNumber) &&
                    await _userRepository.PhoneNumberExistsAsync(userRequest.PhoneNumber))
                    return "This phone number is already in use.";

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(userRequest.Password);
                await _userRepository.CreateUserAsync(
                    userRequest.Username,
                    userRequest.Email,
                    hashedPassword,
                    userRequest.PhoneNumber);

                return null; // Success
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";
            }
        }
    }
}
