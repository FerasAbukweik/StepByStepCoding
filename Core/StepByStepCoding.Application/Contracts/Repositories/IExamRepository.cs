using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface IExamRepository : IRepository<Exam>
{
    Task<(Exam Exam, int QuestionCount)?> GetForPublishAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Exam?> GetForManagementAsync(Guid id, AcademicReadScope scope, bool tracking, CancellationToken ct = default);

    Task<ExamDTO?> GetDetailAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Exam?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<ExamDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
