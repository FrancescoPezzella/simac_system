using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemoryUsageStubController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetMemoryUsage()
        {
            var random = new Random();
            var usage = Math.Round(random.NextDouble()  * 100, 2);

            var memoryData = new
            {
                Timestamp = DateTime.Now,
                UsagePercentage = usage,
                TotalMemoryGB = 16,
                Critical = usage > 85
            };

            return Ok(memoryData);
        }
    }
}
