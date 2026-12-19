using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Api;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.DeleteLectureFile;

public sealed class DeleteLectureFileCommandHandler(
    ILectureFileRepository repository,
    IAcademicAccess access,
    ISignalRService signalR,
    CommitActions actions)
    : IHandler<DeleteLectureFileCommand>
{
    public async Task Handle(DeleteLectureFileCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: false,
            include: [file => file.Lecture], ct: cancellationToken)
            ?? throw new NotFoundException("Lecture file was not found.");

        var lecture = entity.Lecture!;

        if (lecture.Status == LectureStatus.Ended)
            throw new ConflictException("Ended lecture files are read-only.");

        if (lecture.Status == LectureStatus.Live)
            throw new ConflictException("The code file cannot be deleted during a live lecture.");

        CommandChecks.Version(entity, request.Version);

        // Remove attaches the graph, so EF captures the parent's original version before it changes.
        repository.Remove(entity);
        lecture.RegisterFileChange();
        request.LectureId = lecture.Id;

        actions.Enqueue(() => signalR.FileDeleted(entity.LectureId, entity.Id));
    }
}
