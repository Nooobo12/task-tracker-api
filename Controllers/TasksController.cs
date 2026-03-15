using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Dtos;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;
using TaskTrackerApi.Services;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BaseTask>> GetAll()
    {
        var tasks = _taskRepository.GetAll();
        return Ok(tasks);
    }

    [HttpGet("summary")]
    public ActionResult<TaskFilterResult> GetSummary()
    {
        var tasks = _taskRepository.GetAll();
        return Ok(TaskFilterService.GetSummary(tasks));
    }

    [HttpPost("bug")]
    public ActionResult<BugReportTask> CreateBug([FromBody] CreateBugReportTaskRequest request)
    {
        var bug = new BugReportTask(request.Title, request.SeverityLevel);
        _taskRepository.AddBug(bug);

        return CreatedAtAction(nameof(GetAll), new { id = bug.Id }, bug);
    }

    [HttpPost("feature")]
    public ActionResult<FeatureRequestTask> CreateFeature([FromBody] CreateFeatureRequestTaskRequest request)
    {
        var feature = new FeatureRequestTask(request.Title, request.EstimatedHours);
        _taskRepository.AddFeature(feature);

        return CreatedAtAction(nameof(GetAll), new { id = feature.Id }, feature);
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var completed = _taskRepository.Complete(id);

        return completed ? NoContent() : NotFound(new { Message = $"Task with id '{id}' was not found." });
    }
}
