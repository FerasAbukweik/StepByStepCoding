using FluentValidation;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;

public sealed class UpdateSectionCommandHandler(ISectionRepository repository, IUserDirectory users)
    : IHandler<UpdateSectionCommand>
{
    public async Task Handle(UpdateSectionCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetTracking(request.Id, cancellationToken)
            ?? throw new NotFoundException("Section was not found.");

        CommandChecks.Version(entity, request.Version);

        if (request.Name is null && request.InstructorId is null && request.StartTime is null && request.Days is null)
            return;

        if (request.InstructorId is Guid instructorId && instructorId != entity.InstructorId &&
            !await users.IsInRole(instructorId, UserRole.Instructor, cancellationToken))
            throw new ValidationException("The assigned user must be an instructor.");

        entity.Update(
            request.InstructorId ?? entity.InstructorId,
            request.Name ?? entity.Name,
            request.StartTime ?? entity.StartTime,
            request.Days ?? entity.Days);
    }
}
