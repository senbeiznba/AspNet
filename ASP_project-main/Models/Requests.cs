using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Models;

// Используются для тела запросов POST

public record CreateBugReportRequest(string Title, SeverityLevel SeverityLevel);

public record CreateFeatureRequest(string Title, double EstimatedHours);
