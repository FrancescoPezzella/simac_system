using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Domain
{
    public class AccountModel
    {
        [Key] // Primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-increment
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }

        public bool? PushNotifications { get; set; }
        public bool? EmailNotifications { get; set; }
        public bool? SMSNotifications { get; set; }

        public DateTime? LastLogin { get; set; } = DateTime.UtcNow;
        public string? TwoFactorCode { get; set; }
        public bool? TwoFactorAuthentification { get; set; }
        public int SystemRefreshSpeed { get; set; }
    }
}
