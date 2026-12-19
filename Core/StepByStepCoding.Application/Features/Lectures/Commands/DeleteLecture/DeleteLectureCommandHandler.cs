using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Api;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.DeleteLecture;

public sealed class DeleteLectureCommandHandler(
    ILectureRepository repository,
    IAcademicAccess access,
    ILectureFileRepository files,
    ISignalRService signalR,
    CommitActions actions)
    : IHandler<DeleteLectureCommand>
{
    public async Task Handle(DeleteLectureCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: false,
            include: [lecture => lecture.File], ct: cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");

        CommandChecks.Version(entity, request.Version);
        entity.EnsureCanDelete();

        var file = entity.File;
        request.DeletedFileId = file?.Id;

        if (file is not null)
            files.Remove(file);

        repository.Remove(entity);

        if (file is not null)
            actions.Enqueue(() => signalR.FileDeleted(entity.Id, file.Id));
    }
}
