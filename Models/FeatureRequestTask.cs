namespace TaskTrackerApi.Models;

public sealed class FeatureRequestTask : BaseTask
{
    public double EstimatedHours { get; private set; }

    public FeatureRequestTask(string title, double estimatedHours) : base(title)
    {
        if (estimatedHours < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedHours), "Estimated hours cannot be negative.");
        }

        EstimatedHours = estimatedHours;
    }
}
