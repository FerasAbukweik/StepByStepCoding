using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.DTOs.Courses;

public sealed class CreateCourseDTO
{
    [Required, MaxLength(150)]
    public required string Name { get; set; }
}
