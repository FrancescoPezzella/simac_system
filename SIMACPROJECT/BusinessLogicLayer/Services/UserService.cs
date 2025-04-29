using BusinessLogicLayer.Models.DTOs;
using DataAccessLayer.Repositories;
using System.Security.Cryptography;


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

        public async Task UpdateUserProfileAsync(UserProfileDTO dto)
        {
            var user = await _userRepository.GetUserByUsernameAsync(dto.Username);
            if (user != null)
            {
                user.Email = dto.Email;
                user.PhoneNumber = dto.PhoneNumber;
                user.Password = dto.Password;
                user.PushNotifications = dto.PushNotifications;
                user.EmailNotifications = dto.EmailNotifications;
                user.SMSNotifications = dto.SMSNotifications;

                await _userRepository.UpdateUserAsync(user);
            }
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
    }
}
