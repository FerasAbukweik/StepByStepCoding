using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class SectionRepository(ApplicationDbContext context) : Repository<Section>(context), ISectionRepository
{
    public Task<bool> CanReadAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope).AnyAsync(section => section.Id == id, ct);

    public Task<bool> CanManageAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => context.Sections.VisibleTo(scope, forManagement: true).AnyAsync(section => section.Id == id, ct);

    public Task<SectionResult?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Project(Visible(scope)).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Pagination<SectionResult>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Project(Visible(scope, parentId))
            .OrderBy(entity => entity.CourseName)
            .ThenBy(entity => entity.Name)
            .ThenBy(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private static IQueryable<SectionResult> Project(IQueryable<Section> query)
    {
        return query
            .Select(entity => new SectionResult
            {
                Id = entity.Id,
                Version = entity.Version,
                CourseId = entity.CourseId,
                InstructorId = entity.InstructorId,
                Name = entity.Name,
                StartTime = entity.StartTime,
                Days = entity.Days,
                CourseName = entity.Course!.Name,
                HasLiveLecture = entity.Lectures.Any(lecture => lecture.Status == LectureStatus.Live)
            });
    }

    private IQueryable<Section> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.Sections.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.CourseId == parentId.Value);

        return query;
    }
}
