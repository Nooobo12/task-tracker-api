using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static IReadOnlyList<BugReportTask> GetHighSeverityIncompleteBugs(IEnumerable<BaseTask> tasks) =>
        tasks
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && task.SeverityLevel >= SeverityLevel.High)
            .OrderByDescending(task => task.CreatedAt)
            .ToList();

    public static double GetTotalEstimatedHoursForIncompleteFeatures(IEnumerable<BaseTask> tasks) =>
        tasks
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);

    public static TaskFilterResult GetSummary(IEnumerable<BaseTask> tasks) => new(
        GetHighSeverityIncompleteBugs(tasks),
        GetTotalEstimatedHoursForIncompleteFeatures(tasks));
}

public sealed record TaskFilterResult(
    IReadOnlyList<BugReportTask> HighSeverityIncompleteBugs,
    double TotalEstimatedHoursForIncompleteFeatures);
