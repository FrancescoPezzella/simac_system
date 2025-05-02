using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NetworkUsageStubController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetNetworkUsage()
        {
            var random = new Random();
            var usage = Math.Round(random.NextDouble() * 100, 2);

            var NetworkData = new
            {
                Timestamp = DateTime.Now,
                UsagePercentage = usage,
                DownloadSpeedMbps = Math.Round(random.NextDouble() * 100, 2),
                UploadSpeedMbps = Math.Round(random.NextDouble() * 100, 2),
                Critical = usage > 80
            };

            return Ok(NetworkData);
        }
    }
}
