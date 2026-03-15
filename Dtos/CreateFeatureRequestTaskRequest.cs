using System.ComponentModel.DataAnnotations;

namespace TaskTrackerApi.Dtos;

public sealed record CreateFeatureRequestTaskRequest(
    [property: Required, MinLength(3)] string Title,
    [property: Range(0, double.MaxValue)] double EstimatedHours);
