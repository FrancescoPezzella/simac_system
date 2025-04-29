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
