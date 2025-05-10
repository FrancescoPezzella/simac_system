using Microsoft.AspNetCore.Mvc;
using BusinessLogicLayer.Models.ViewModels;

namespace SIMACPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesStubController : ControllerBase
    {
        private static readonly string[] DeviceTypes = new[]
        {
            "Entry Scanner", "Check-In Kiosk", "Door Lock", "Gate Controller", "Locker Access"
        };

        private static readonly string[] Locations = new[]
        {
            "Fontys Campus R10", "Hizmet", "JumpSquare", "Eindhoven City Hall", "Very Important Building D"
        };

        private static readonly List<(string DeviceId, string Type, string Location)> DeviceDefinitions = Enumerable.Range(1, 30)
            .Select(i =>
            {
                string prefix = i < 10 ? "EIN_00" : "EIN_0";
                return (
                    DeviceId: $"{prefix}{i}",
                    Type: DeviceTypes[i % DeviceTypes.Length],
                    Location: Locations[i % Locations.Length]
                );
            }).ToList();

        private static readonly Random random = new Random();

        [HttpGet]
        public IActionResult GetDevices()
        {
            var devices = DeviceDefinitions.Select(device =>
            {
                bool isOnline = random.NextDouble() > 0.1; //here to make it 90% chance online
                bool isCritical = !isOnline; // && random.NextDouble() > 0.5;

                var minutesAgo = random.Next(1, 10000);
                var lastSeen = DateTime.Now.AddMinutes(-minutesAgo);

                return new DeviceStatusCardViewModel
                {
                    DeviceId = device.DeviceId,
                    Type = device.Type,
                    Location = device.Location,
                    Status = isOnline ? "Online" : "Offline",
                    Critical = isCritical,
                    LastSeen = lastSeen,
                    Info = new Dictionary<string, string>
                    {
                        { "Firmware", $"1.{random.Next(0, 5)}.{random.Next(0, 10)}" },
                        { "Battery", $"{random.Next(5, 100)}%" }
                    }
                };
            }).ToList();

            return Ok(devices);
        }
    }
}
