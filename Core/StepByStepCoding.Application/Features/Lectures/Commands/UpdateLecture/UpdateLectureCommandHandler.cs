using FluentValidation;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Common;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;

public sealed class UpdateLectureCommandHandler(
    ILectureRepository repository,
    IAcademicAccess access,
    ILectureFileRepository files)
    : IHandler<UpdateLectureCommand>
{
    public async Task Handle(UpdateLectureCommand request, CancellationToken cancellationToken)
    {
        var editFile = request.FileName is not null || request.Language.HasValue || request.InitialCode is not null;

        var entity = await repository.GetForManagementAsync(
            request.Id, access.CurrentScope(), tracking: true,
            include: editFile ? [lecture => lecture.File] : null, ct: cancellationToken)
            ?? throw new NotFoundException("Lecture was not found.");

        CommandChecks.Version(entity, request.Version);

        if (!editFile && request.Title is null && request.ScheduledStart is null)
            return;

        entity.Update(request.Title ?? entity.Title, request.ScheduledStart ?? entity.ScheduledStart);

        if (!editFile)
            return;

        var file = entity.File;
        if (file is null)
        {
            if (request.FileId.HasValue || request.FileVersion.HasValue)
                throw new ConflictException("The lecture file no longer exists.");

            if (request.FileName is null)
                throw new ValidationException("A file name is required to create a lecture file.");

            if (!string.IsNullOrEmpty(request.InitialCode))
                throw new ValidationException("Create the lecture file before editing its content.");

            files.Add(new LectureFile(entity.Id, request.FileName, request.Language ?? ProgrammingLanguage.Cpp));
            return;
        }

        if (request.FileId.HasValue && request.FileId != file.Id)
            throw new ValidationException("The file does not belong to this lecture.");

        if (request.FileVersion is Guid version)
            CommandChecks.Version(file, version);

        file.Update(
            request.FileName ?? file.FileName,
            request.Language ?? file.Language,
            request.InitialCode ?? file.SavedContent);

        // Invalidate the actual file even when the patch omitted its ID.
        request.FileId = file.Id;
    }
}
