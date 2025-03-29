using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages.System
{
    public class AnalyticsModel : PageModel
    {
        private readonly Random _random = new Random();

        public void OnGet()
        {
        }
        public JsonResult OnGetMetricData(string metricType)
        {
            // Generate time labels (reusable for all metrics)
            var labels = GenerateTimeLabels();

            // Get data based on requested metric type
            var (data, unit) = metricType.ToLower() switch
            {
                "temperature" => (GenerateTemperatureData(), "°C"),
                "disk" => (GenerateDiskData(), "MB/s"),
                _ => (GenerateGpuData(), "%") // Default to GPU
            };

            return new JsonResult(new
            {
                labels,
                data,
                unit,
                average = CalculateAverage(data)
            });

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
                data[i] = _random.Next(1, 101); // 1-100%
            }
            return data;
        }

        private int[] GenerateTemperatureData()
        {
            var data = new int[10];
            for (int i = 0; i < 10; i++)
            {
                data[i] = _random.Next(0, 101); // 0-100°C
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