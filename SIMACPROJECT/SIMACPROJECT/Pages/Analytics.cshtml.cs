using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SIMACPROJECT.Pages
{
    public class AnalyticsModel : PageModel
    {
        public void OnGet()
        {
        }

        public JsonResult OnGetGpuData()
        {
            // Get current hour (24h format)
            var now = DateTime.Now;
            var currentHour = now.Hour;

            // Generate labels for last 6 hours
            var labels = new string[6];
            for (int i = 0; i < 6; i++)
            {
                var hour = currentHour - 5 + i;
                labels[i] = $"{(hour < 0 ? 24 + hour : hour):00}:00";
            }

            // Mock GPU utilization data (percentages)
            var random = new Random();
            var gpuData = new int[6];
            for (int i = 0; i < 6; i++)
            {
                // Base value between 50-80% with some randomness
                gpuData[i] = random.Next(50, 81);
            }

            return new JsonResult(new
            {
                labels,
                gpuData,
                average = CalculateAverage(gpuData)
            });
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