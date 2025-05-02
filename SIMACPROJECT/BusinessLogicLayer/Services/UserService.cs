using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Repositories;

namespace BusinessLogicLayer.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserProfileDTO?> GetUserProfileAsync(string username)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);
            if (user == null) return null;

            return new UserProfileDTO
            {
                Username = user.Username,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Password = user.Password,
                PushNotifications = user.PushNotifications ?? false,
                EmailNotifications = user.EmailNotifications ?? false,
                SMSNotifications = user.SMSNotifications ?? false
            };
        }

        public async Task<string?> UpdateUserProfileAsync(UserProfileDTO dto)
        {
            try
            {
                var user = await _userRepository.GetUserByUsernameAsync(dto.Username);

                if (user == null)
                    return "User not found";

                if (user.PhoneNumber != dto.PhoneNumber)
                {
                    // Validate phone number if provided
                    if (!string.IsNullOrEmpty(dto.PhoneNumber))
                    {
                        if (await _userRepository.PhoneNumberExistsAsync(dto.PhoneNumber))
                            return "This phone number is already in use.";
                    }
                    user.PhoneNumber = dto.PhoneNumber;
                }

                // For scalability in the future, not possible to change passwords yet
                if (!string.IsNullOrEmpty(dto.Password))
                    user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

                user.PushNotifications = dto.PushNotifications;
                user.EmailNotifications = dto.EmailNotifications;
                user.SMSNotifications = dto.SMSNotifications;

                await _userRepository.UpdateUserAsync(user);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error updating profile: {ex.Message}";
            }
        }

        public async Task<string> GetRoleFromUsernameAsync(string username)
        {
            return await _userRepository.GetRoleByUsername(username);
        }

        public async Task DeleteAccountAsync(string username)
        {
            await _userRepository.DeleteUserByUsernameAsync(username);
        }
    }
}
