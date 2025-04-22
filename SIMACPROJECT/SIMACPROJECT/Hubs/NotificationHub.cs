using Microsoft.AspNetCore.SignalR;

namespace SIMACPROJECT.Hubs
{
    public class NotificationHub : Hub
    {
        // Optional: Add methods if needed later
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
    }
}
