//using BusinessLogicLayer.Interfaces;

//namespace SIMACPROJECT.Services
//{
//    public class FixedNotificationService : IHostedService, IDisposable
//    {
//        private readonly INotificationBroadcaster _broadcaster;
//        private Timer _timer;

//        public FixedNotificationService(INotificationBroadcaster broadcaster)
//        {
//            _broadcaster = broadcaster;
//        }

//        public Task StartAsync(CancellationToken cancellationToken)
//        {
//            // Send a notification every 10 seconds
//            _timer = new Timer(SendNotification, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
//            return Task.CompletedTask;
//        }

//        private void SendNotification(object state)
//        {
//            _broadcaster.SendNotificationAsync("This is a fixed notification to test SignalR.");
//        }

//        public Task StopAsync(CancellationToken cancellationToken)
//        {
//            _timer?.Change(Timeout.Infinite, 0);
//            return Task.CompletedTask;
//        }

//        public void Dispose()
//        {
//            _timer?.Dispose();
//        }
//    }
//}
