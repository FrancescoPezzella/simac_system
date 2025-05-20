using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers.francescoControllers
{
    // LogsController.cs
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly LogService _logService;
        private readonly Random _random = new Random();

        public LogsController(LogService logService)
        {
            _logService = logService;
        }

        [HttpGet("random")]
        public async Task<IActionResult> GenerateRandomLog()
        {
            try
            {
                var log = await _logService.GenerateRandomLogAsync();
                return Ok(log);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
