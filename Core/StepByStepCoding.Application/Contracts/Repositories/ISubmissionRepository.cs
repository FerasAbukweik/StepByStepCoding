using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface ISubmissionRepository : IRepository<Submission>
{
    Task<(Submission Submission, decimal MaxScore)?> GetForGradingAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Submission?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Submission?> GetByAttemptAndQuestionAsync(Guid attemptId, Guid questionId, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<SubmissionListDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, Guid? questionId = null, CancellationToken cancellationToken = default);
}
