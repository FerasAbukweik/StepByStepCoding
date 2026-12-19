using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class LectureFileRepository(ApplicationDbContext context) : Repository<LectureFile>(context), ILectureFileRepository
{
    public void AddWorkspaceFile(WorkspaceFile file) => context.WorkspaceFiles.Add(file);

    public Task<Guid?> GetWorkspaceFileIdAsync(Guid userId, CancellationToken ct = default)
    {
        return context.WorkspaceFiles
            .Where(file => file.UserId == userId)
            .Select(file => (Guid?)file.Id)
            .SingleOrDefaultAsync(ct);
    }

    public async Task<CodeFile?> GetWorkspaceFileAsync(Guid id, AcademicReadScope scope, bool forEdit, CancellationToken ct = default)
    {
        var query = context.WorkspaceFiles.VisibleTo(scope);

        if (!forEdit)
            query = query.AsNoTracking();

        return await query.SingleOrDefaultAsync(file => file.Id == id, ct);
    }

    public Task<LectureFile?> GetAccessibleAsync(Guid id, AcademicReadScope scope, bool forEdit, CancellationToken ct = default)
    {
        if (forEdit)
            return GetForManagementAsync(id, scope, tracking: true, include: [file => file.Lecture], ct: ct);

        return Visible(scope).SingleOrDefaultAsync(file => file.Id == id, ct);
    }

    public Task<Guid?> GetVisibleVersionAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
    {
        var versions = id == scope.WorkspaceFileId
            ? context.WorkspaceFiles.VisibleTo(scope).Where(file => file.Id == id).Select(file => (Guid?)file.Version)
            : Visible(scope).Where(file => file.Id == id).Select(file => (Guid?)file.Version);

        return versions.SingleOrDefaultAsync(ct);
    }

    public Task<LectureFile?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<LectureFile, object?>>?[]? include = null,
        CancellationToken ct = default)
    {
        var query = context.LectureFiles.VisibleTo(scope, forManagement: true)
            .ApplyIncludes(include);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(entity => entity.Id == id, ct);
    }

    public Task<Guid?> GetIdByLectureAsync(Guid lectureId, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope, lectureId).Select(file => (Guid?)file.Id).SingleOrDefaultAsync(ct);

    public Task<LectureFile?> GetByLectureAsync(Guid lectureId, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope, lectureId).SingleOrDefaultAsync(ct);

    public Task<Pagination<LectureFileListDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Visible(scope, parentId)
            .Select(entity => new LectureFileListDTO
            {
                Id = entity.Id,
                Version = entity.Version,
                LectureId = entity.LectureId,
                FileName = entity.FileName,
                Language = entity.Language,
                SavedRevision = entity.SavedRevision
            })
            .OrderBy(entity => entity.FileName)
            .ThenBy(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private IQueryable<LectureFile> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.LectureFiles.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.LectureId == parentId.Value);

        return query;
    }
}
