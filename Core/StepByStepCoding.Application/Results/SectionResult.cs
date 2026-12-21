using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Results;

public sealed class SectionResult
{
    public required Guid Id { get; init; }
    public required Guid Version { get; init; }
    public required Guid CourseId { get; init; }
    public required Guid InstructorId { get; init; }
    public required string Name { get; init; }
    public required TimeOnly StartTime { get; init; }
    public required IReadOnlyList<DaysEnum> Days { get; init; }
    public required string CourseName { get; init; }
    public bool HasLiveLecture { get; init; }
}
