using System.ComponentModel.DataAnnotations;
using BusinessLogicLayer.Validations;

namespace BusinessLogicLayer.Models
{
    public class AddAccount
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [EmailFormat]
        public string Email { get; set; }

        [StringLength(25, ErrorMessage = "Phone number cannot exceed 25 numbers.")]
        [PhoneNumberFormat]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        public DateTime? LastLogin { get; set; } = DateTime.UtcNow;
    }
}
