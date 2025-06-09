using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Repositories;
using System.Security.Cryptography;
using DataAccessLayer.Interfaces;


namespace BusinessLogicLayer.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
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
                SMSNotifications = user.SMSNotifications ?? false,
                TwoFactorAuthentification = user.TwoFactorAuthentification ?? false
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
                user.TwoFactorAuthentification = dto.TwoFactorAuthentification;
                user.SystemRefreshSpeed = dto.SystemRefreshSpeed;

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

        public async Task AddTwoFactorCode(string username)
        {
            var code = GenerateTwoFactorCode();
            await _userRepository.AddTwoFactorCode(username, code);
        }
        
        public async Task<string> GetTwoFactorCode(string username)
        {
            await AddTwoFactorCode(username);
            
            return await _userRepository.GetTwoFactorCode(username);
        }

        public async Task RemoveTwoFactorCode(string username)
        { 
            await _userRepository.RemoveTwoFactorCode(username);
        }
        
        private string GenerateTwoFactorCode()
        {
            int length = 6;
            
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var code = new char[length];
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[length];
            rng.GetBytes(bytes);

            for (int i = 0; i < length; i++)
            {
                code[i] = chars[bytes[i] % chars.Length];
            }

            return new string(code);
        }

        public async Task<bool> TwoFactorIsEnabled(string username)
        {
            return await _userRepository.TwoFactorIsEnabled(username) ?? false;
        }

        public async Task<int> SystemRefreshSpeed(string username)
        {
            return await _userRepository.SystemRefreshSpeed(username);
        }
    }
}
