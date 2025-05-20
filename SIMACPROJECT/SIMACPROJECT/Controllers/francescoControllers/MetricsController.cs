using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers.francescoControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly Random _random = new Random();


        [HttpGet("{metricType}")]
        public IActionResult Get(string metricType)
        {
            // 1. (500) "Fail" to deliver data on occasions (10% chance)
            if (_random.Next(1, 11) > 9)
            {
                return StatusCode(500, new { error = "Internal Server Error" });
            }

            // 2. (429) Too Many Requests (10% chance)
            if (_random.Next(1, 11) > 9)
            {
                return StatusCode(429, new
                {
                    error = "Rate limit exceeded",
                    retryAfter = 60 // seconds
                });
            }

            // 3. (503) Service Unavailable (10% chance)
            if (_random.Next(1, 11) > 9)
            {
                return StatusCode(503, new
                {
                    error = "Service temporarily unavailable",
                    maintenanceWindow = "Back online at " + DateTime.Now.AddMinutes(30).ToString("HH:mm")
                });
            }

            var labels = GenerateTimeLabels();
            var (data, unit) = GetMetricData(metricType);

            return Ok(new
            {
                labels,
                data,
                unit,
                average = CalculateAverage(data)
            });
        }

        private (int[], string) GetMetricData(string metricType)
        {
            return metricType.ToLower() switch
            {
                "temperature" => (GenerateTemperatureData(), "°C"),
                "memory" => (GenerateMemoryData(), "%"),
                "disk" => (GenerateDiskData(), "MB/s"),
                "devices" => (GenerateDisconnectedDevices(), "devices"),
                _ => (GenerateGpuData(), "%")
            };
        }

        private string[] GenerateTimeLabels()
        {
            var now = DateTime.Now;
            var currentHour = now.Hour;
            var labels = new string[10];

            for (int i = 0; i < 10; i++)
            {
                var hour = currentHour - 9 + i;
                labels[i] = $"{(hour < 0 ? 24 + hour : hour):00}:00";
            }
            return labels;
        }

        private int[] GenerateGpuData()
        {
            var data = new int[10];
            for (int i = 0; i < 10; i++)
            {
                data[i] = _random.Next(5, 101); // 5-100%
            }
            return data;
        }

        private int[] GenerateMemoryData()
        {
            const int minMemory = 20;
            const int maxMemory = 95;
            const int baseVariation = 5;
            const int spikeChance = 15;
            const int spikeMultiplier = 3; // How much larger spikes are than normal fluctuations

            var data = new int[10];
            int currentMemory = _random.Next(30, 61);  // Start between 30-60%
            bool isSpikeActive = false;
            int spikeDuration = 0;

            for (int i = 0; i < 10; i++)
            {
                // Check for spike start (but not during an existing spike)
                if (!isSpikeActive && _random.Next(1, 101) <= spikeChance)
                {
                    isSpikeActive = true;
                    spikeDuration = _random.Next(1, 4); // Spikes last 1-3 intervals
                }

                if (isSpikeActive)
                {
                    // During spike - larger increases
                    currentMemory += _random.Next(baseVariation * spikeMultiplier, baseVariation * (spikeMultiplier + 2));
                    spikeDuration--;

                    if (spikeDuration <= 0)
                    {
                        isSpikeActive = false;
                        // Post-spike drop
                        currentMemory -= _random.Next(baseVariation * 2, baseVariation * 3);
                    }
                }
                else
                {
                    // Normal operation - small fluctuations
                    currentMemory += _random.Next(-baseVariation, baseVariation + 1);
                }

                // Ensure memory stays within bounds
                currentMemory = Math.Clamp(currentMemory, minMemory, maxMemory);
                data[i] = currentMemory;
            }

            return data;
        }

        private int[] GenerateTemperatureData()
        {
            var data = new int[10];
            int currentTemp = 50;  // Starting temperature
            const int minTemp = 0;
            const int maxTemp = 100;

            for (int i = 0; i < 10; i++)
            {
                // Apply a random fluctuation of -20 to +20
                currentTemp += _random.Next(-20, 21);

                currentTemp = Math.Max(currentTemp, minTemp);
                currentTemp = Math.Min(currentTemp, maxTemp);

                data[i] = currentTemp;
            }
            return data;
        }

        private int[] GenerateDiskData()
        {
            var data = new int[10];
            for (int i = 0; i < 10; i++)
            {
                data[i] = _random.Next(50, 201); // 50-200 MB/s
            }
            return data;
        }

        private int[] GenerateDisconnectedDevices()
        {
            // Adjust these if you want to change probabilities
            const int totalDevices = 10; // Total devices in the system
            const int initialMinDisconnected = 0; // Start with 0-2 disconnected
            const int initialMaxDisconnected = 2;
            const int disconnectionChance = 25; // 25% chance to start disconnection event
            const int minDisconnectionDuration = 1;
            const int maxDisconnectionDuration = 2;
            const int minDevicesDisconnectedPerStep = 1;
            const int maxDevicesDisconnectedPerStep = 2;
            const int minDevicesReconnectedPerStep = 1;
            const int maxDevicesReconnectedPerStep = 2;
            const int normalFluctuationChance = 20; // 20% chance for normal fluctuations

            var data = new int[10];
            int currentDisconnected = _random.Next(initialMinDisconnected, initialMaxDisconnected + 1);
            bool isDisconnectionEvent = false;
            int disconnectionDuration = 0;

            for (int i = 0; i < 10; i++)
            {
                // Check if a disconnection event should start
                if (!isDisconnectionEvent && _random.Next(1, 101) <= disconnectionChance)
                {
                    isDisconnectionEvent = true;
                    disconnectionDuration = _random.Next(minDisconnectionDuration, maxDisconnectionDuration + 1);
                }

                if (isDisconnectionEvent)
                {
                    // More devices get disconnected during event
                    int newlyDisconnected = _random.Next(minDevicesDisconnectedPerStep, maxDevicesDisconnectedPerStep + 1);
                    currentDisconnected = Math.Min(currentDisconnected + newlyDisconnected, totalDevices);
                    disconnectionDuration--;

                    if (disconnectionDuration <= 0)
                    {
                        isDisconnectionEvent = false;
                        // Some devices reconnect after event
                        int reconnected = _random.Next(minDevicesReconnectedPerStep, maxDevicesReconnectedPerStep + 1);
                        currentDisconnected = Math.Max(currentDisconnected - reconnected, 0);
                    }
                }
                else if (_random.Next(1, 101) <= normalFluctuationChance)
                {
                    // Normal minor fluctuations (single device changes)
                    currentDisconnected += _random.Next(0, 2) == 0 ? -1 : 1;
                    currentDisconnected = Math.Clamp(currentDisconnected, 0, totalDevices);
                }

                data[i] = currentDisconnected;
            }

            return data;
        }

        private double CalculateAverage(int[] values)
        {
            if (values == null || values.Length == 0)
                return 0;

            double sum = 0;
            foreach (var value in values)
            {
                sum += value;
            }
            return sum / values.Length;
        }
    }
}
