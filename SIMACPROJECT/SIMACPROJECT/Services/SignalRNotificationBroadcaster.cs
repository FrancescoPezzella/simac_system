using BusinessLogicLayer.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using SIMACPROJECT.Hubs;

namespace SIMACPROJECT.Services
{
    public class SignalRNotificationBroadcaster : INotificationBroadcaster
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotificationBroadcaster(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        //public Task SendNotificationAsync(string message)
        //{
        //    return _hubContext.Clients.All.SendAsync("ReceiveNotification", message);
        //}
        public async Task SendNotificationAsync(string message)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Notification", message);
        }
    }
}
