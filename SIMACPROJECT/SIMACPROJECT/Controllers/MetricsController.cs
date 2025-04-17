using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly Random _random = new Random();


        [HttpGet("{metricType}")]
        public IActionResult Get(string metricType)
        {
            // Intentionally deliver no data on occasions and let system handle it
            if (_random.Next(1, 11) > 8)  // 20% chance of failure
            {
                return StatusCode(500, new { error = "Internal Server Error" });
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
                "disk" => (GenerateDiskData(), "MB/s"),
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

        private int[] GenerateTemperatureData()
        {
            var data = new int[10];
            int currentTemp = 10;  // Starting temperature

            for (int i = 0; i < 10; i++)
            {
                // Apply a random fluctuation of -3 to +3
                currentTemp += _random.Next(-3, 4);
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
