using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Commands.FinishExamAttempt;

public sealed class FinishExamAttemptCommandHandler(
    IExamAttemptRepository repository,
    IAcademicAccess access,
    TimeProvider clock)
    : IHandler<FinishExamAttemptCommand>
{
    public async Task Handle(FinishExamAttemptCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForFinishAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Attempt was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.Finish(clock.GetUtcNow());
    }
}
