using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.DeleteExam;

public sealed class DeleteExamCommandHandler(IExamRepository repository, IAcademicAccess access)
    : IHandler<DeleteExamCommand>
{
    public async Task Handle(DeleteExamCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: false, cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.EnsureDraft();

        repository.Remove(entity);
    }
}
