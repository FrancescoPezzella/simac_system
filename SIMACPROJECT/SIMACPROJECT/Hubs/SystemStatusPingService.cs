using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using System.Threading;
using System.Threading.Tasks;
using SIMACPROJECT.Hubs;

namespace SIMACPROJECT.Hubs
{
    public class SystemStatusPingService : BackgroundService
    {
        private readonly IHubContext<SystemStatusHub> _hubContext;

        public SystemStatusPingService(IHubContext<SystemStatusHub> hubContext)
        {
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveUpdate");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken); // Adjust interval here
            }
        }
    }
}
