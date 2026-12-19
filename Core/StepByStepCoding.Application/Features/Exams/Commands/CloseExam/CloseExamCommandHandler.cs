using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.CloseExam;

public sealed class CloseExamCommandHandler(IExamRepository repository, IAcademicAccess access)
    : IHandler<CloseExamCommand>
{
    public async Task Handle(CloseExamCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true, cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.Close();
    }
}
