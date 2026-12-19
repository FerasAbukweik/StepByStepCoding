using System.Linq.Expressions;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface ILectureFileRepository : IRepository<LectureFile>
{
    void AddWorkspaceFile(WorkspaceFile file);

    Task<Guid?> GetWorkspaceFileIdAsync(Guid userId, CancellationToken ct = default);

    Task<CodeFile?> GetWorkspaceFileAsync(Guid id, AcademicReadScope scope, bool forEdit, CancellationToken ct = default);

    Task<LectureFile?> GetAccessibleAsync(Guid id, AcademicReadScope scope, bool forEdit, CancellationToken ct = default);

    Task<Guid?> GetVisibleVersionAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<LectureFile?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<LectureFile, object?>>?[]? include = null,
        CancellationToken ct = default);

    Task<Guid?> GetIdByLectureAsync(Guid lectureId, AcademicReadScope scope, CancellationToken ct = default);

    Task<LectureFile?> GetByLectureAsync(Guid lectureId, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<LectureFileListDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
