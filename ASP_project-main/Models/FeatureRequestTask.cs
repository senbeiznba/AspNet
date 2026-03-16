namespace TaskTrackerAPI.Models;

public class FeatureRequestTask : BaseTask
{
    public double EstimatedHours { get; set; }

    public FeatureRequestTask(string title, double estimatedHours)
    {
        Title = title;
        EstimatedHours = estimatedHours;
    }
}
