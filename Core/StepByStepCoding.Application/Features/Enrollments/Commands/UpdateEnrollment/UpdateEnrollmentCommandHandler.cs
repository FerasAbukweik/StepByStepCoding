using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Commands.UpdateEnrollment;

public sealed class UpdateEnrollmentCommandHandler(IEnrollmentRepository repository, IAcademicAccess access)
    : IHandler<UpdateEnrollmentCommand>
{
    public async Task Handle(UpdateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true, cancellationToken)
            ?? throw new NotFoundException("Enrollment was not found.");

        CommandChecks.Version(entity, request.Version);

        if (request.Active is bool active)
            entity.Update(active);
    }
}
