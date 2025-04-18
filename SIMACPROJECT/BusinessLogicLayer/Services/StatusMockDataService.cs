using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services;

public class StatusMockDataService
{
    public List<StatusMockData> GetStatusMockData()
    {
        List<StatusMockData> statusMockData = new List<StatusMockData>();
        
        double percentage = generateRandomPercentage();
        statusMockData.Add(new StatusMockData
        {
            Name = "CPU Usage",
            Percentage = percentage,
            Comments = GenerateRandomComments(percentage)
        });
        
        percentage = generateRandomPercentage();
        statusMockData.Add(new StatusMockData
        {
            Name = "Memory Usage",
            Percentage = percentage,
            Comments = GenerateRandomComments(percentage)
        });
        
        percentage = generateRandomPercentage();
        statusMockData.Add(new StatusMockData
        {
            Name = "Disk Usage",
            Percentage = percentage,
            Comments = GenerateRandomComments(percentage)
        });
        
        percentage = generateRandomPercentage();
        statusMockData.Add(new StatusMockData
        {
            Name = "Network Usage",
            Percentage = percentage,
            Comments = GenerateRandomComments(percentage)
        });
        
        return statusMockData;
    }
    private readonly Random _random = new Random();
    
    public double generateRandomPercentage()
    {
        return Math.Round(_random.NextDouble() * 100, 2);
    }

    public List<string> GenerateRandomComments(double percentage)
    {
        List<string> comments = new List<string>();
        
        if (percentage < 25)
        {
            comments.Add("Low Usage");    
            comments.Add("Low Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 25 && percentage < 50)
        {
            comments.Add("Moderate Usage");    
            comments.Add("Medium Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 50 && percentage < 75)
        {
            comments.Add("High Usage");    
            comments.Add("Higher Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 75)
        {
            comments.Add("Extreme Usage");    
            comments.Add("Very High Temperature");    
            comments.Add("ALERT!");    
        }
        
        return comments;
    }

    public List<StatusMockData> SortUsage(string parameter)
    {
        var mockDataObj = GetStatusMockData();
        List<StatusMockData> sortedMockData = new List<StatusMockData>();

        if (parameter == "very-high")
        {
            foreach (var obj in mockDataObj)
            {
                if (obj.Percentage > 75)
                {
                    sortedMockData.Add(obj);
                }
            }
        }
        else if (parameter == "high")
        {
            foreach (var obj in mockDataObj)
            {
                if (obj.Percentage > 50 && obj.Percentage < 75)
                {
                    sortedMockData.Add(obj);
                }
            }
        }
        else if (parameter == "medium")
        {
            foreach (var obj in mockDataObj)
            {
                if (obj.Percentage > 25 && obj.Percentage < 50)
                {
                    sortedMockData.Add(obj);
                }
            }
        }
        else
        {
            foreach (var obj in mockDataObj)
            {
                if (obj.Percentage < 25)
                {
                    sortedMockData.Add(obj);
                }
            }   
        }
        
        return sortedMockData;
    }
    
    public List<StatusMockData> SortAlphabetically(string parameter)
    {
        var mockDataObj = GetStatusMockData();
        List<StatusMockData> sortedMockData = new List<StatusMockData>();

        if (parameter == "asc")
        {
            sortedMockData = mockDataObj.OrderBy(x => x.Name).ToList();
        }
        else
        {
            sortedMockData = mockDataObj.OrderByDescending(x => x.Name).ToList();
        }
        
        return sortedMockData;
    }
}