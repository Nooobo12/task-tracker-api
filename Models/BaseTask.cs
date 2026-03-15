namespace TaskTrackerApi.Models;

public abstract class BaseTask
{
    public delegate void TaskCompletedHandler(BaseTask completedTask);
    public event TaskCompletedHandler? OnTaskCompleted;

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; private set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public bool IsCompleted { get; private set; }

    protected BaseTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        Title = title;
    }

    public void CompleteTask()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        OnTaskCompleted?.Invoke(this);
    }
}
