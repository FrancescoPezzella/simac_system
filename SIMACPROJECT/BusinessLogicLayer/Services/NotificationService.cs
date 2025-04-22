using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Models;
using Microsoft.AspNetCore.SignalR;

namespace BusinessLogicLayer.Services
{
    public class NotificationService
    {
        private readonly INotificationBroadcaster _broadcaster;

        public NotificationService(INotificationBroadcaster broadcaster)
        {
            _broadcaster = broadcaster;
        }

        private static List<Notification> _notifications = new()
        {
            new Notification { Id = 1, Message = "Welcome to the site!", Timestamp = DateTime.Now.AddMinutes(-15), IsRead = false },
            new Notification { Id = 2, Message = "You have a new message.", Timestamp = DateTime.Now.AddMinutes(-5), IsRead = false },
        };

        public List<Notification> GetAll() => _notifications.OrderByDescending(n => n.Timestamp).ToList();

        // Add notification to the list and broadcast it using SignalR
        public void AddNotification(string message)
        {
            var newNotification = new Notification
            {
                Id = _notifications.Max(n => n.Id) + 1,
                Message = message,
                Timestamp = DateTime.Now,
                IsRead = false
            };
            _notifications.Add(newNotification);
            _broadcaster.SendNotificationAsync(message); // Send via SignalR
        }

        // Add automatic notifications (like when an alert is triggered)
        public void AddAutomaticNotification(string message)
        {
            // Automatically add to the list as well
            AddNotification(message); // Reuse AddNotification to keep it in sync
        }
    }
}
