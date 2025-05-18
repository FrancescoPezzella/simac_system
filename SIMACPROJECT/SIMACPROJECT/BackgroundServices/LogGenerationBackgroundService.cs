using BusinessLogicLayer.Services;

namespace SIMACPROJECT.BackgroundServices
{
    public class LogGenerationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<LogGenerationBackgroundService> _logger;

        public LogGenerationBackgroundService(
            IServiceProvider services,
            ILogger<LogGenerationBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Log Generation Background Service is starting");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _services.CreateScope())
                    {
                        var logService = scope.ServiceProvider.GetRequiredService<LogService>();
                        await logService.StartRandomLogGeneration(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in log generation background service");
                }
            }

            _logger.LogInformation("Log Generation Background Service is stopping");
        }
    }
}
