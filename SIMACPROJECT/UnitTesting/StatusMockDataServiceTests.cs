using Moq;
using Xunit;
using BusinessLogicLayer.Services;
using System.Linq;
using BusinessLogicLayer.Models;

namespace UnitTesting
{
    public class StatusMockDataServiceTests
    {
        [Fact]
        public void SortUsage_ShouldReturnCorrectlySortedMockData()
        {
            var statusMockDataService = new StatusMockDataService();
            var sortedMockData = statusMockDataService.SortUsage("very-high");

            var result = sortedMockData.All(x => x.Percentage > 75);
            Assert.True(result);
        }

        [Fact]
        public void SortAlphabetically_ShouldSortAscending()
        {
            var statusMockDataService = new StatusMockDataService();
            var sortedMockData = statusMockDataService.SortAlphabetically("asc");

            var result = sortedMockData.SequenceEqual(sortedMockData.OrderBy(x => x.Name));
            Assert.True(result);
        }

        [Fact]
        public void SortAlphabetically_ShouldSortDescending()
        {
            var statusMockDataService = new StatusMockDataService();
            var sortedMockData = statusMockDataService.SortAlphabetically("desc");

            var result = sortedMockData.SequenceEqual(sortedMockData.OrderByDescending(x => x.Name));
            Assert.True(result);
        }
    }
}
