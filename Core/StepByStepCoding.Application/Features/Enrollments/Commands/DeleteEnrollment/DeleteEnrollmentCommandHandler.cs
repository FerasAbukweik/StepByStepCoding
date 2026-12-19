using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.DeleteEnrollment;

public sealed class DeleteEnrollmentCommandHandler(IEnrollmentRepository repository, IAcademicAccess access)
    : IHandler<DeleteEnrollmentCommand>
{
    public async Task Handle(DeleteEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: false, cancellationToken)
            ?? throw new NotFoundException("Enrollment was not found.");

        CommandChecks.Version(entity, request.Version);

        repository.Remove(entity);
    }
}
