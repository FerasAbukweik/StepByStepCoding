namespace StepByStepCoding.Application.Features.Courses.DTOs;

public sealed class CourseDTO
{
    public required Guid Id { get; init; }

    public required Guid Version { get; init; }

    public required string Name { get; init; }
}
