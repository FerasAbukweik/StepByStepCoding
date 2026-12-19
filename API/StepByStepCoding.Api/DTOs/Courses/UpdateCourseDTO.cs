using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.DTOs.Courses;

public sealed class UpdateCourseDTO
{
    public required Guid Version { get; set; }

    [MaxLength(150)]
    public string? Name { get; set; }
}
