using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.PublishExam;

public sealed class PublishExamCommandHandler(
    IExamRepository repository,
    IAcademicAccess access,
    TimeProvider clock)
    : IHandler<PublishExamCommand>
{
    public async Task Handle(PublishExamCommand request, CancellationToken cancellationToken)
    {
        var (entity, count) = await repository.GetForPublishAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Exam was not found.");

        CommandChecks.Version(entity, request.Version);

        entity.Publish(count, clock.GetUtcNow());
    }
}
