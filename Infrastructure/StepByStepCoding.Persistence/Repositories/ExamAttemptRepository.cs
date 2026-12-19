using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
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

    public Task<ExamAttempt?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Pagination<ExamAttempt>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Visible(scope, parentId)
            .OrderBy(entity => entity.StartedAt)
            .ThenBy(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private IQueryable<ExamAttempt> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.ExamAttempts.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.ExamId == parentId.Value);

        return query;
    }
}
