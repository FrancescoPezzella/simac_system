using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services
{
    // Services/NotificationService.cs
    public class NotificationService
    {
        private readonly List<Notification> _notifications =
        [
            new Notification { Message = "A new user has been given a role", Type = "info" },
            new Notification { Message = "Maintenance will happen in 1 hour", Type = "info" },
            new Notification { Message = "New software update available", Type = "info" },
            new Notification { Message = "Ksenia posted a new video", Type = "info" },

            new Notification { Message = "High CPU Usage detected", Type = "warning" },
            new Notification { Message = "High Disk Usage detected", Type = "warning" },
            new Notification { Message = "High Memory Usage detected", Type = "warning" },
            new Notification { Message = "High Network Usage detected", Type = "warning" },
            new Notification { Message = "System temperature critical", Type = "warning" },
            new Notification { Message = "Andreea's feet pictures leaked", Type = "warning" },

            new Notification { Message = "System has been updated", Type = "success" },
            new Notification { Message = "Successfully breached the matrix", Type = "success" },
            new Notification { Message = "Habemus Papam", Type = "success" },

            new Notification { Message = "Device 1 disconnected", Type = "error" },
            new Notification { Message = "Device 2 disconnected", Type = "error" },
            new Notification { Message = "Failed to connect to the server", Type = "error" },
            new Notification { Message = "Maya found unconscious after 15 minutes of work", Type = "error" },
        ];

        public Notification GetRandomNotification()
        {
            var random = new Random();
            return _notifications[random.Next(_notifications.Count)];
        }

        public int GetRandomInterval()
        {
            return new Random().Next(30, 61); // 30-60 seconds
        }
    }
}
