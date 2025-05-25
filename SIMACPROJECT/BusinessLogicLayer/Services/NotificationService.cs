using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services
{
    // Services/NotificationService.cs
    public class NotificationService
    {
        private readonly List<Notification> _notifications =
        [
            new Notification { Message = "Maintenance will happen in 1 hour", Type = "info" },
            new Notification { Message = "New software update available", Type = "info" },
            new Notification { Message = "Reality patch 1.2 deployed", Type = "info" },
            new Notification { Message = "Time anomaly detected near sector 7", Type = "info" },
            new Notification { Message = "Ksenia posted a new video", Type = "info" },

            new Notification { Message = "High CPU Usage detected", Type = "warning" },
            new Notification { Message = "High Disk Usage detected", Type = "warning" },
            new Notification { Message = "High Memory Usage detected", Type = "warning" },
            new Notification { Message = "High Network Usage detected", Type = "warning" },
            new Notification { Message = "System temperature critical", Type = "warning" },
            new Notification { Message = "A wild NullReferenceException appeared", Type = "warning" },
            new Notification { Message = "Andreea's feet pictures leaked", Type = "warning" },

            new Notification { Message = "System has been updated", Type = "success" },
            new Notification { Message = "Successfully breached the matrix", Type = "success" },
            new Notification { Message = "Code compiled on the first try. A miracle.", Type = "success" },
            new Notification { Message = "Habemus Papam", Type = "success" },

            new Notification { Message = "Device 77 disconnected", Type = "error" },
            new Notification { Message = "Critical error: Common sense not found", Type = "error" },
            new Notification { Message = "Firewall breached by cat walking on keyboard", Type = "error" },
            new Notification { Message = "Maya found unconscious for unknown reasons", Type = "error" },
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
