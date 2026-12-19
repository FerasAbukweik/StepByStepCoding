using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamAttempts.Commands.StartExamAttempt;

public sealed class StartExamAttemptCommandHandler(
    IExamAttemptRepository repository,
    IAcademicAccess access,
    TimeProvider clock,
    IExamRepository examRepository)
    : IHandler<StartExamAttemptCommand, Guid>
{
    public async Task<Guid> Handle(StartExamAttemptCommand request, CancellationToken cancellationToken)
    {
        access.RequireCurrentStudent(request.StudentId);

        var exam = await examRepository.GetVisibleAsync(request.ExamId, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        var entity = exam.StartAttempt(request.StudentId, clock.GetUtcNow());
        repository.Add(entity);

        return entity.Id;
    }
}
