using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    BugReportTask AddBug(BugReportTask task);
    FeatureRequestTask AddFeature(FeatureRequestTask task);
    bool Complete(Guid id);
}
