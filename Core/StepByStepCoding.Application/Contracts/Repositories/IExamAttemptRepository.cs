using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface IExamAttemptRepository : IRepository<ExamAttempt>
{
    Task<ExamAttempt?> GetForFinishAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<(ExamAttempt Attempt, bool BelongsToExam)?> GetForSubmissionAsync(
        Guid id,
        Guid questionId,
        AcademicReadScope scope,
        CancellationToken ct = default);

    Task<ExamAttempt?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<ExamAttempt>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
