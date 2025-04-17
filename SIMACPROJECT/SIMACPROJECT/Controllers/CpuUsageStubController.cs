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
            var cpuData = new
            {
                Timestamp = DateTime.Now,
                UsagePercentage = 68.5,
                Cores = 4,
                Critical = false
            };

            return Ok(cpuData);
        }
    }
}
