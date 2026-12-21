using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Results;

public sealed class ExamAttemptResult
{
    public required Guid Id { get; init; }
    public required Guid Version { get; init; }
    public required Guid ExamId { get; init; }
    public required Guid StudentId { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required AttemptStatus Status { get; init; }
    public decimal? Mark { get; init; }
    public int SubmissionsCount { get; init; }
    public int GradedCount { get; init; }
}
