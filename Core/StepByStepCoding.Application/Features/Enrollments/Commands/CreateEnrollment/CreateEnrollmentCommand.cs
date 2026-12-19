using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.CreateEnrollment;

public sealed class CreateEnrollmentCommand : IRequest<Guid>
{
    public required Guid SectionId { get; set; }

    public required Guid StudentId { get; set; }
}
