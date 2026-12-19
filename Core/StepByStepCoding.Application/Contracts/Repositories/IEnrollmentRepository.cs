using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<Enrollment?> GetForManagementAsync(Guid id, AcademicReadScope scope, bool tracking, CancellationToken ct = default);

    Task<Enrollment?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<Enrollment>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
