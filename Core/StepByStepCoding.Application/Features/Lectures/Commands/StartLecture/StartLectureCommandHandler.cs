using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.StartLecture;

public sealed class StartLectureCommandHandler(
    ILectureRepository repository,
    IAcademicAccess access,
    TimeProvider clock)
    : IHandler<StartLectureCommand>
{
    public async Task Handle(StartLectureCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true, ct: cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.Start(clock.GetUtcNow());
    }
}
