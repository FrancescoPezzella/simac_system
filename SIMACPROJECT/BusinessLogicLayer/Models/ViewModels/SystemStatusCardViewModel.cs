using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Models.ViewModels
{
    public class SystemStatusCardViewModel
    {
        public string Name { get; set; }
        public double UsagePercentage { get; set; }
        public string Timestamp { get; set; }
        public Dictionary<string, string> Info { get; set; } = new();
        public bool Critical { get; set; }
    }
}