using DataAccessLayer.Domain;
using DataAccessLayer.Interfaces;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Services
{
    public class LogService
    {
        private readonly ILogRepository _logRepository;
        private readonly Random _random = new Random();
        private readonly ILogger<LogService> _logger;

        public LogService(
            ILogRepository logRepository, ILogger<LogService> logger)
        {
            _logRepository = logRepository;
            _logger = logger;
        }

        public async Task<LogModel> GenerateRandomLogAsync()
        {
            try
            {
                return await _logRepository.GenerateRandomLogAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating random log");
                throw;
            }
        }
        public async Task StartRandomLogGeneration(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting random log generation service");

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Wait random time between 5-10 minutes while someone is running the server
                    var delayMinutes = _random.Next(5, 10);
                    await Task.Delay(TimeSpan.FromMinutes(delayMinutes), cancellationToken);

                    // Generate the log
                    var log = await GenerateRandomLogAsync();
                    _logger.LogInformation("Generated random log: {Action} at {Time}",
                        log.Action, log.LogTime);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Random log generation service stopped");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in random log generation");
                }
            }
        }
    }
}
