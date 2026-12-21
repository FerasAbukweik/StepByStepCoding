using System.ComponentModel.DataAnnotations;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.DTOs.Sections;

public sealed class UpdateSectionDTO
{
    public required Guid Version { get; set; }

    public Guid? InstructorId { get; set; }

    [MaxLength(150)]
    public string? Name { get; set; }

    public TimeOnly? StartTime { get; set; }

    public IReadOnlyList<DaysEnum>? Days { get; set; }
}
