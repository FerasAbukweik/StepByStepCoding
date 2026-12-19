using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface ISectionRepository : IRepository<Section>
{
    Task<bool> CanReadAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<bool> CanManageAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<SectionResult?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<SectionResult>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
