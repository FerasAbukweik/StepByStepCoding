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

public sealed class EnrollmentRepository(ApplicationDbContext context) : Repository<Enrollment>(context), IEnrollmentRepository
{
    public Task<Enrollment?> GetForManagementAsync(Guid id, AcademicReadScope scope, bool tracking, CancellationToken ct = default)
    {
        IQueryable<Enrollment> query = context.Enrollments.VisibleTo(scope, forManagement: true);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(entity => entity.Id == id, ct);
    }

    public Task<Enrollment?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Pagination<Enrollment>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Visible(scope, parentId)
            .OrderByDescending(entity => entity.Status == EnrollmentStatus.Active)
            .ThenByDescending(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private IQueryable<Enrollment> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.Enrollments.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.SectionId == parentId.Value);

        return query;
    }
}
