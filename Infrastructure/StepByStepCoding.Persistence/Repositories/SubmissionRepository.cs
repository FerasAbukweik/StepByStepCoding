using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class SubmissionRepository(ApplicationDbContext context) : Repository<Submission>(context), ISubmissionRepository
{
    public async Task<(Submission Submission, decimal MaxScore)?> GetForGradingAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
    {
        var result = await context.Submissions.VisibleTo(scope, forManagement: true)
            .Where(submission => submission.Id == id)
            .Select(submission => new { Submission = submission, submission.Question!.MaxScore })
            .SingleOrDefaultAsync(ct);

        return result is null ? null : (result.Submission, result.MaxScore);
    }

    public Task<Submission?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Submission?> GetByAttemptAndQuestionAsync(Guid attemptId, Guid questionId, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope, attemptId, questionId).SingleOrDefaultAsync(ct);

    public Task<Pagination<SubmissionListDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, Guid? questionId = null, CancellationToken cancellationToken = default)
    {
        return Visible(scope, parentId, questionId)
            .Select(entity => new SubmissionListDTO
            {
                Id = entity.Id,
                Version = entity.Version,
                AttemptId = entity.AttemptId,
                QuestionId = entity.QuestionId,
                Language = entity.Language,
                SubmittedAt = entity.SubmittedAt,
                Score = entity.Score,
                ReviewedBy = entity.ReviewedBy,
                ReviewedAt = entity.ReviewedAt
            })
            .OrderByDescending(entity => entity.SubmittedAt)
            .ThenByDescending(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private IQueryable<Submission> Visible(AcademicReadScope scope, Guid? parentId = null, Guid? questionId = null)
    {
        var query = context.Submissions.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.AttemptId == parentId.Value);

        if (questionId.HasValue)
            query = query.Where(entity => entity.QuestionId == questionId.Value);

        return query;
    }
}
