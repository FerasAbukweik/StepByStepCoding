using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;

internal static class FileDetailDTOExtensionMethods
{
    public static FileDetailDTO ToDTO(this CodeFile entity)
    {
        return new FileDetailDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            LectureId = (entity as LectureFile)?.LectureId,
            UserId = (entity as WorkspaceFile)?.UserId,
            FileName = entity.FileName,
            Language = entity.Language,
            SavedContent = entity.SavedContent,
            SavedRevision = entity.SavedRevision
        };
    }
}
