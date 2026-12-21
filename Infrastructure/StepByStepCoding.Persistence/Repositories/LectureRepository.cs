using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class LectureRepository(ApplicationDbContext context) : Repository<Lecture>(context), ILectureRepository
{
    public async Task<(Lecture Lecture, Guid? FileId)?> GetForEndAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
    {
        var result = await context.Lectures.VisibleTo(scope, forManagement: true)
            .Where(lecture => lecture.Id == id)
            .Select(lecture => new { Lecture = lecture, FileId = lecture.File == null ? (Guid?)null : lecture.File.Id })
            .SingleOrDefaultAsync(ct);

        return result is null ? null : (result.Lecture, result.FileId);
    }

    public Task<Lecture?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<Lecture, object?>>?[]? include = null,
        CancellationToken ct = default)
    {
        var query = context.Lectures.VisibleTo(scope, forManagement: true)
            .ApplyIncludes(include);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(entity => entity.Id == id, ct);
    }

    public Task<LectureDTO?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Project(Visible(scope)).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Pagination<LectureDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Project(Visible(scope, parentId))
            .OrderBy(entity => entity.Status == LectureStatus.Live ? 0 : entity.StartedAt.HasValue ? 1 : 2)
            .ThenByDescending(entity => entity.StartedAt)
            .ThenByDescending(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private static IQueryable<LectureDTO> Project(IQueryable<Lecture> query)
    {
        return query
            .Select(entity => new LectureDTO
            {
                Id = entity.Id,
                Version = entity.Version,
                SectionId = entity.SectionId,
                FileId = entity.File == null ? null : entity.File.Id,
                Title = entity.Title,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                Status = entity.Status,
                CourseName = entity.Section!.Course!.Name,
                InstructorId = entity.Section.InstructorId
            });
    }

    private IQueryable<Lecture> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.Lectures.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.SectionId == parentId.Value);

        return query;
    }
}
