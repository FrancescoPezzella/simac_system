using Xunit;
using BusinessLogicLayer.Models.DTOs;
using System;
using BusinessLogicLayer.Models.ViewModels;


namespace UnitTesting
{
    public class CpuUsageViewModelTests
    {
        [Fact]
        public void CpuUsageViewModel_ShouldInitializeProperties()
        {
            var timestamp = DateTime.Now;
            var usage = 75.5;
            var cores = 8;
            var critical = true;

            var model = new CpuUsageViewModel
            {
                Timestamp = timestamp,
                UsagePercentage = usage,
                Cores = cores,
                Critical = critical
            };

            Assert.Equal(timestamp, model.Timestamp);
            Assert.Equal(usage, model.UsagePercentage);
            Assert.Equal(cores, model.Cores);
            Assert.Equal(critical, model.Critical);
        }
    }
}
