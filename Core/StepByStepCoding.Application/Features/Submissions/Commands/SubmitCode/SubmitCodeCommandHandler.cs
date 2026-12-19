using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Submissions.Commands.SubmitCode;

public sealed class SubmitCodeCommandHandler(
    ISubmissionRepository repository,
    IExamAttemptRepository attempts,
    IAcademicAccess access,
    TimeProvider clock)
    : IHandler<SubmitCodeCommand, Guid>
{
    public async Task<Guid> Handle(SubmitCodeCommand request, CancellationToken cancellationToken)
    {
        var (attempt, belongsToExam) = await attempts.GetForSubmissionAsync(
            request.AttemptId, request.QuestionId, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Attempt was not found.");

        var now = clock.GetUtcNow();

        attempt.RegisterSubmission(now, belongsToExam);

        var entity = new Submission(attempt.Id, request.QuestionId, request.SubmittedCode, request.Language, now);

        repository.Add(entity);

        return entity.Id;
    }
}
