using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Sections.DTOs;

public sealed class SectionDTO
{
    public required Guid Id { get; init; }

    public required Guid Version { get; init; }

    public required Guid CourseId { get; init; }

    public required Guid InstructorId { get; init; }

    public required string Name { get; init; }

    public required TimeOnly StartTime { get; init; }

    public required IReadOnlyList<DaysEnum> Days { get; init; }

    public string CourseName { get; init; } = "";

    public string InstructorName { get; init; } = "";

    public bool HasLiveLecture { get; init; }
}
