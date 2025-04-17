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
    
    public double generateRandomPercentage()
    {
        Random random = new Random();
        return Math.Round(random.NextDouble() * 100, 2);
    }

    public List<string> GenerateRandomComments(double percentage)
    {
        List<string> comments = new List<string>();
        
        if (percentage < 25)
        {
            comments.Add("Low CPU Usage");    
            comments.Add("Low Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 25 && percentage < 50)
        {
            comments.Add("Moderate CPU Usage");    
            comments.Add("Medium Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 50 && percentage < 75)
        {
            comments.Add("High CPU Usage");    
            comments.Add("Higher Temperature");    
            comments.Add("All good!");    
        }
        
        else if (percentage > 75)
        {
            comments.Add("Extreme CPU Usage");    
            comments.Add("Very High Temperature");    
            comments.Add("ALERT!");    
        }
        
        return comments;
    }
}