using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.DTOs.Realtime;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Services;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.SaveChanges;

public sealed class SaveChangesCommandHandler(
    IAcademicAccess access,
    ILectureFileRepository files)
    : IHandler<SaveChangesCommand, CodeChangesDTO>
{
    public async Task<CodeChangesDTO> Handle(SaveChangesCommand request, CancellationToken cancellationToken)
    {
        var file = await files.GetRequiredFileAsync(request.FileId, access.CurrentScope(), forEdit: true, ct: cancellationToken);

        var errors = new List<string>();

        if (file is LectureFile lectureFile && lectureFile.Lecture?.Status != LectureStatus.Live)
            errors.Add("Code changes require a live lecture.");

        if (file.SavedRevision != request.BaseRevision)
            errors.Add("The code revision changed. Request the file again.");

        if (errors.Count > 0)
            throw new ConflictException(string.Join(" ", errors));

        var content = CodeEditApplicator.Apply(file.SavedContent, request.ChangeSets);
        file.Update(
            request.FileName ?? file.FileName,
            request.Language ?? file.Language,
            content);

        return new CodeChangesDTO
        {
            FileId = file.Id,
            FileName = file.FileName,
            Language = file.Language,
            LectureId = (file as LectureFile)?.LectureId,
            BatchId = request.BatchId,
            BaseRevision = request.BaseRevision,
            Revision = file.SavedRevision,
            ChangeSets = request.ChangeSets
        };
    }
}
