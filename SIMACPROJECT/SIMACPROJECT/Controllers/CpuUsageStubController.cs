using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CpuUsageStubController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCpuUsage()
        {
            var random = new Random();
            var usage = Math.Round(random.NextDouble() * 100, 2);

            var cpuData = new
            {
                Timestamp = DateTime.Now,
                UsagePercentage = usage,
                Cores = 4,
                Critical = usage > 80
            };

            return Ok(cpuData);
        }
    }
}
