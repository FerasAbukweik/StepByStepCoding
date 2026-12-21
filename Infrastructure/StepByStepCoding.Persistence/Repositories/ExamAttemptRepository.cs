using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class ExamAttemptRepository(ApplicationDbContext context) : Repository<ExamAttempt>(context), IExamAttemptRepository
{
    public Task<ExamAttempt?> GetForFinishAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => context.ExamAttempts.OwnedByStudent(scope).SingleOrDefaultAsync(attempt => attempt.Id == id, ct);

    public async Task<(ExamAttempt Attempt, bool BelongsToExam)?> GetForSubmissionAsync(
        Guid id,
        Guid questionId,
        AcademicReadScope scope,
        CancellationToken ct = default)
    {
        var exams = context.Exams.VisibleTo(scope);

        var result = await context.ExamAttempts.OwnedByStudent(scope)
            .Where(attempt => attempt.Id == id && exams.Any(exam => exam.Id == attempt.ExamId))
            .Include(attempt => attempt.Exam)
            .Select(attempt => new
            {
                Attempt = attempt,
                BelongsToExam = attempt.Exam!.Questions.Any(question => question.Id == questionId)
            })
            .SingleOrDefaultAsync(ct);

        return result is null ? null : (result.Attempt, result.BelongsToExam);
    }

    public Task<ExamAttemptResult?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Project(Visible(scope).Where(
            entity => entity.Id == id || (scope.Role == UserRole.Student && entity.ExamId == id)))
            .SingleOrDefaultAsync(ct);

    public Task<Pagination<ExamAttemptResult>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Project(Visible(scope, parentId))
            .OrderByDescending(entity => entity.StartedAt)
            .ThenByDescending(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private static IQueryable<ExamAttemptResult> Project(IQueryable<ExamAttempt> query)
    {
        return query.Select(entity => new ExamAttemptResult
        {
            Id = entity.Id,
            Version = entity.Version,
            ExamId = entity.ExamId,
            StudentId = entity.StudentId,
            StartedAt = entity.StartedAt,
            ExpiresAt = entity.ExpiresAt,
            Status = entity.Status,
            Mark = entity.Submissions.Any(submission => submission.Score != null)
                ? entity.Submissions.Sum(submission => submission.Score)
                : null,
            SubmissionsCount = entity.Submissions.Count(),
            GradedCount = entity.Submissions.Count(submission => submission.Score != null)
        });
    }

    private IQueryable<ExamAttempt> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.ExamAttempts.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.ExamId == parentId.Value);

        return query;
    }
}
