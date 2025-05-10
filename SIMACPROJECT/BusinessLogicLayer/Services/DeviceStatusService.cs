using BusinessLogicLayer.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class DeviceStatusService
    {
        public async Task<List<DeviceStatusCardViewModel>> GetDeviceStatusesAsync()
        {
            //this line is for latency but can be deleted
            await Task.Delay(50);

            return new List<DeviceStatusCardViewModel>
            {
                new()
                {
                    DeviceId = "ENT_001",
                    Type = "Entry Scanner",
                    Location = "Building A - Main Door",
                    Status = "Online",
                    Critical = false,
                    LastSeen = DateTime.Now.AddMinutes(-2),
                    LinkedSystem = "Education Portal",
                    Info = new()
                    {
                        {"Firmware", "v1.4.3"},
                        {"Battery", "100%"},
                        {"Access Logs", "Enabled"}
                    }
                },
                new()
                {
                    DeviceId = "CHK_045",
                    Type = "Check-In Kiosk",
                    Location = "Campus B - Lobby",
                    Status = "Offline",
                    Critical = true,
                    LastSeen = DateTime.Now.AddHours(-2),
                    LinkedSystem = "Attendance API",
                    Info = new()
                    {
                        {"Firmware", "v1.2.7"},
                        {"Battery", "Low"},
                        {"Access Logs", "Disabled"}
                    }
                }
            };
        }
    }
}
