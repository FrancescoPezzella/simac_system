using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiskUsageStubController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetDiskUsage()
        {
            var random = new Random();
            var usage = Math.Round(random.NextDouble() * 100, 2);

            var diskData = new
            {
                Timestamp = DateTime.Now,
                UsagePercentage = usage,
                TotalSpaceGB = 512,
                UsedSpaceGB = Math.Round(usage / 100 * 512, 2),
                Critical = usage > 80
            };

            return Ok(diskData);
        }
    }
}
