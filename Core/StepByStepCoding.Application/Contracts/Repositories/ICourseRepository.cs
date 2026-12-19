using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface ICourseRepository : IRepository<Course>
{
    Task<Course?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken cancellationToken = default);

    Task<Pagination<Course>> GetPage(AcademicReadScope scope, PageRequestDTO page, CancellationToken cancellationToken = default);
}
