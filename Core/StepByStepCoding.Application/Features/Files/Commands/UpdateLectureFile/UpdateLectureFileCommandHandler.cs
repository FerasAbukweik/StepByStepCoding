using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;

public sealed class UpdateLectureFileCommandHandler(ILectureFileRepository repository, IAcademicAccess access)
    : IHandler<UpdateLectureFileCommand>
{
    public async Task Handle(UpdateLectureFileCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true,
            include: [file => file.Lecture], ct: cancellationToken)
            ?? throw new NotFoundException("Lecture file was not found.");

        var lecture = entity.Lecture!;

        if (lecture.Status == LectureStatus.Ended)
            throw new ConflictException("Ended lecture files are read-only.");

        if (lecture.Status == LectureStatus.Live)
            throw new ConflictException("Use SaveChanges to edit code during a live lecture.");

        CommandChecks.Version(entity, request.Version);

        if (request.FileName is null && request.Language is null && request.SavedContent is null)
            return;

        entity.Update(
            request.FileName ?? entity.FileName,
            request.Language ?? entity.Language,
            request.SavedContent ?? entity.SavedContent);

        lecture.RegisterFileChange();
        request.LectureId = lecture.Id;
    }
}
