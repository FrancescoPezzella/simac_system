using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.ViewModels.DTOs
{
    public class UserProfileDTO
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        public bool PushNotifications { get; set; }
        public bool EmailNotifications { get; set; }
        public bool SMSNotifications { get; set; }
    }
}
