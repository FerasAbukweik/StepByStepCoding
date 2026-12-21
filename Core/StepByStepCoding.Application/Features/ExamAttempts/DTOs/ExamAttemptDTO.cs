using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.ExamAttempts.DTOs;

public sealed class ExamAttemptDTO
{
    public required Guid Id { get; init; }

    public required Guid Version { get; init; }

    public required Guid ExamId { get; init; }

    public required string StudentName { get; init; }

    public required Guid StudentId { get; init; }

    public required DateTimeOffset StartedAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }

    public required AttemptStatus Status { get; init; }

    public decimal? Mark { get; init; }

    public int SubmissionsCount { get; init; }

    public int GradedCount { get; init; }
}
