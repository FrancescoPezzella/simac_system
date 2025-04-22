using BusinessLogicLayer.Services;
using Microsoft.AspNetCore.Mvc;

namespace SIMACPROJECT.Controllers
{
    [Route("api/test")]
    public class TestController : Controller
    {
        private readonly NotificationService _notificationService;
        public TestController(NotificationService service)
        {
            _notificationService = service;
        }

        [HttpGet("send")]
        public IActionResult Send()
        {
            _notificationService.AddNotification("🚀 New SignalR Notification!");
            return Ok();
        }
    }

}
