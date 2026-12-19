using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Submissions.Commands.GradeSubmission;

public sealed class GradeSubmissionCommandHandler(
    ISubmissionRepository repository,
    IAcademicAccess access,
    TimeProvider clock)
    : IHandler<GradeSubmissionCommand>
{
    public async Task Handle(GradeSubmissionCommand request, CancellationToken cancellationToken)
    {
        var scope = access.CurrentScope();

        var (entity, maxScore) = await repository.GetForGradingAsync(request.Id, scope, cancellationToken)
            ?? throw new NotFoundException("Submission was not found.");

        CommandChecks.Version(entity, request.Version);

        entity.Grade(request.Score, maxScore, request.Feedback, scope.UserId, clock.GetUtcNow());
    }
}
