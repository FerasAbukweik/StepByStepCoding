using System.Linq.Expressions;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface ILectureRepository : IRepository<Lecture>
{
    Task<(Lecture Lecture, Guid? FileId)?> GetForEndAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Lecture?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<Lecture, object?>>?[]? include = null,
        CancellationToken ct = default);

    Task<LectureDTO?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<LectureDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
