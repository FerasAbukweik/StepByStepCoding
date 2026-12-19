using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.DeleteEnrollment;

public sealed class DeleteEnrollmentCommand : IRequest
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }
}
