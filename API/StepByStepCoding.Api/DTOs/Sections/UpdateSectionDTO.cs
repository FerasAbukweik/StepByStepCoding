using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.DTOs.Sections;

public sealed class UpdateSectionDTO
{
    public required Guid Version { get; set; }

    public Guid? InstructorId { get; set; }

    [MaxLength(150)]
    public string? Name { get; set; }
}
