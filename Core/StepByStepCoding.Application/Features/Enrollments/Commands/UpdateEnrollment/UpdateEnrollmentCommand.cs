using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.UpdateEnrollment;

public sealed class UpdateEnrollmentCommand : IRequest
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public bool? Active { get; set; }
}
