using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Features.Files;

internal static class FileRepositoryExtensions
{
    public static async Task<CodeFile> GetRequiredFileAsync(
        this ILectureFileRepository files,
        Guid id,
        AcademicReadScope scope,
        bool forEdit,
        CancellationToken ct)
    {
        CodeFile? file = id == scope.WorkspaceFileId
            ? await files.GetWorkspaceFileAsync(id, scope, forEdit, ct)
            : await files.GetAccessibleAsync(id, scope, forEdit, ct);

        return file ?? throw new NotFoundException("File was not found.");
    }
}
