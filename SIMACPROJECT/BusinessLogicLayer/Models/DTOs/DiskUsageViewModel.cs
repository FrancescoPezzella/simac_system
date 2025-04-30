using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Models.DTOs
{
    public class DiskUsageViewModel
    {
        public DateTime Timestamp { get; set; }
        public double UsagePercentage { get; set; }
        public int TotalSpaceGB { get; set; }
        public double UsedSpaceGB { get; set; }
        public bool Critical { get; set; }
    }
}
