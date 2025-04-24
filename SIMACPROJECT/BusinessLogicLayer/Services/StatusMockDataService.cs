using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services;

public class StatusMockDataService
{
    private readonly NotificationService _notificationService;

    public StatusMockDataService(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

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

        // Check for "ALERT!" in the comments and add to the notifications list
        foreach (var status in statusMockData)
        {
            foreach (var comment in status.Comments)
            {
                if (comment.Contains("ALERT", StringComparison.OrdinalIgnoreCase)) // Case insensitive match
                {
                    // Add an automatic notification to the list
                    string alertMessage = $"ALERT: {status.Name} - {comment}";
                    _notificationService.AddNotification(alertMessage);
                }
            }
        }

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