using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Api;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.EndLecture;

public sealed class EndLectureCommandHandler(
    ILectureRepository repository,
    IAcademicAccess access,
    TimeProvider clock,
    ISignalRService signalR,
    CommitActions actions)
    : IHandler<EndLectureCommand>
{
    public async Task Handle(EndLectureCommand request, CancellationToken cancellationToken)
    {
        var (entity, fileId) = await repository.GetForEndAsync(request.Id, access.CurrentScope(), cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.End(clock.GetUtcNow());

        if (fileId is Guid id)
            actions.Enqueue(() => signalR.LectureEnded(entity.Id, id));
    }
}
