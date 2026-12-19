namespace StepByStepCoding.DTOs.Enrollments;

public sealed class UpdateEnrollmentDTO
{
    public required Guid Version { get; set; }

    public bool? Active { get; set; }
}
