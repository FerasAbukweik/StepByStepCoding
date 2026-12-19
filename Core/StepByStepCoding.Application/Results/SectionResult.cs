namespace StepByStepCoding.Application.Results;

public sealed class SectionResult
{
    public required Guid Id { get; init; }
    public required Guid Version { get; init; }
    public required Guid CourseId { get; init; }
    public required Guid InstructorId { get; init; }
    public required string Name { get; init; }
    public required string CourseName { get; init; }
}
