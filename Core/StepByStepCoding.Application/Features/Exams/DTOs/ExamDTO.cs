using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Exams.DTOs;

public sealed class ExamDTO
{
    public Guid InstructorId { get; init; }

    public required Guid Id { get; init; }

    public required Guid Version { get; init; }

    public required Guid SectionId { get; init; }

    public required string Title { get; init; }

    public required string? Instructions { get; init; }

    public required DateTimeOffset StartsAt { get; init; }

    public required DateTimeOffset Deadline { get; init; }

    public required int DurationMinutes { get; init; }

    public required ExamStatus Status { get; init; }
    public required string CourseName { get; init; }
    public required string SectionName { get; init; }
    public decimal TotalMark { get; init; }
    public int QuestionsCount { get; init; }
}
