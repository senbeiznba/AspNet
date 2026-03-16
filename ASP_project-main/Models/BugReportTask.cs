namespace TaskTrackerAPI.Models;

public enum SeverityLevel
{
    Low,
    Medium,
    High
}

public class BugReportTask : BaseTask
{
    public SeverityLevel SeverityLevel { get; set; }

    public BugReportTask(string title, SeverityLevel severityLevel)
    {
        Title = title;
        SeverityLevel = severityLevel;
    }
}
