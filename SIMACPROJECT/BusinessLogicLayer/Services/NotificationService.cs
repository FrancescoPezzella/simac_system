using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services
{
    // Services/NotificationService.cs
    public class NotificationService
    {
        private readonly List<Notification> _notifications =
        [
            new Notification { Message = "Maintenance will happen in 1 hour", Type = "info" },
            new Notification { Message = "Device disconnected", Type = "error" },
            new Notification { Message = "New software update available", Type = "info" },
            new Notification { Message = "System performance degraded", Type = "error" },
            new Notification { Message = "Backup completed successfully", Type = "success" },
            new Notification { Message = "Security patch installed", Type = "success" },
            new Notification { Message = "High memory usage detected", Type = "warning" },
            new Notification { Message = "New messages in your inbox", Type = "info" }
        ];

        public Notification GetRandomNotification()
        {
            var random = new Random();
            return _notifications[random.Next(_notifications.Count)];
        }

        public int GetRandomInterval()
        {
            return new Random().Next(10, 21); // 10-20 seconds
        }
    }
}
