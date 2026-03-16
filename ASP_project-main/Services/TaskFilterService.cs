using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Services;

public static class TaskFilterService
{
    /// <summary>
    /// Возвращает незавершённые BugReportTask с High severity,
    /// отсортированные по дате создания (новые первые).
    /// </summary>
    public static IEnumerable<BugReportTask> GetHighSeverityBugs(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<BugReportTask>()                              // только BugReportTask
            .Where(t => !t.IsCompleted                            // незавершённые
                     && t.SeverityLevel == SeverityLevel.High)    // только High
            .OrderByDescending(t => t.CreatedAt);                 // новые первые
    }

    /// <summary>
    /// Возвращает сумму EstimatedHours всех незавершённых FeatureRequestTask.
    /// </summary>
    public static double GetTotalEstimatedHours(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<FeatureRequestTask>()         // только FeatureRequestTask
            .Where(t => !t.IsCompleted)           // незавершённые
            .Sum(t => t.EstimatedHours);          // суммируем часы
    }
}
