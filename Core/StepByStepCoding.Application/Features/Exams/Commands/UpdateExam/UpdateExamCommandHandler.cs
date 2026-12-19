using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.UpdateExam;

public sealed class UpdateExamCommandHandler(IExamRepository repository, IAcademicAccess access)
    : IHandler<UpdateExamCommand>
{
    public async Task Handle(UpdateExamCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true, cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        CommandChecks.Version(entity, request.Version);

        if (request.Title is null && request.Instructions is null && request.StartsAt is null &&
            request.Deadline is null && request.DurationMinutes is null)
            return;

        entity.Update(
            request.Title ?? entity.Title,
            request.Instructions ?? entity.Instructions,
            request.StartsAt ?? entity.StartsAt,
            request.Deadline ?? entity.Deadline,
            request.DurationMinutes ?? entity.DurationMinutes);
    }
}
