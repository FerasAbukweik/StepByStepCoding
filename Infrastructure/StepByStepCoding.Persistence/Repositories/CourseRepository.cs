using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class CourseRepository(ApplicationDbContext context) : Repository<Course>(context), ICourseRepository
{
    public Task<Course?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken cancellationToken = default)
        => Visible(scope).SingleOrDefaultAsync(course => course.Id == id, cancellationToken);

    public Task<Pagination<Course>> GetPage(AcademicReadScope scope, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Visible(scope)
            .OrderBy(entity => entity.Name)
            .ThenBy(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private IQueryable<Course> Visible(AcademicReadScope scope)
        => context.Courses.AsNoTracking().VisibleTo(scope, context.Sections);
}
