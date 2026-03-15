using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();
    private readonly object _lock = new();

    public InMemoryTaskRepository()
    {
        var seedBug = new BugReportTask("Login page crashes on invalid token", SeverityLevel.Critical);
        seedBug.OnTaskCompleted += HandleTaskCompleted;

        var seedFeature = new FeatureRequestTask("Add dark mode support", 12);
        seedFeature.OnTaskCompleted += HandleTaskCompleted;

        _tasks.Add(seedBug);
        _tasks.Add(seedFeature);
    }

    public IEnumerable<BaseTask> GetAll()
    {
        lock (_lock)
        {
            return _tasks.ToList();
        }
    }

    public BaseTask? GetById(Guid id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public BugReportTask AddBug(BugReportTask task)
    {
        task.OnTaskCompleted += HandleTaskCompleted;

        lock (_lock)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public FeatureRequestTask AddFeature(FeatureRequestTask task)
    {
        task.OnTaskCompleted += HandleTaskCompleted;

        lock (_lock)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public bool Complete(Guid id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return false;
            }

            task.CompleteTask();
            return true;
        }
    }

    private static void HandleTaskCompleted(BaseTask completedTask)
    {
        Console.WriteLine($"Task completed: {completedTask.Title} ({completedTask.Id}) at {DateTime.UtcNow:O}");
    }
}
