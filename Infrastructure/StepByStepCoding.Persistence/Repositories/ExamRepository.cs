using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class ExamRepository(ApplicationDbContext context) : Repository<Exam>(context), IExamRepository
{
    public async Task<(Exam Exam, int QuestionCount)?> GetForPublishAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
    {
        var result = await context.Exams.VisibleTo(scope, forManagement: true)
            .Where(exam => exam.Id == id)
            .Select(exam => new { Exam = exam, QuestionCount = exam.Questions.Count })
            .SingleOrDefaultAsync(ct);

        return result is null ? null : (result.Exam, result.QuestionCount);
    }

    public Task<Exam?> GetForManagementAsync(Guid id, AcademicReadScope scope, bool tracking, CancellationToken ct = default)
    {
        IQueryable<Exam> query = context.Exams.VisibleTo(scope, forManagement: true);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(entity => entity.Id == id, ct);
    }

    public Task<ExamDTO?> GetDetailAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
    {
        return Project(Visible(scope)).SingleOrDefaultAsync(exam => exam.Id == id, ct);
    }

    public Task<Exam?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Visible(scope).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public async Task<ExamPagination> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        var (skip, size) = page.ToOffset();
        var now = DateTimeOffset.UtcNow;
        var visible = Visible(scope, parentId);
        var ordered = Project(visible)
            .OrderBy(entity =>
                entity.Status == ExamStatus.Published && entity.Deadline > now ? 0 :
                entity.Status == ExamStatus.Draft ? 1 : 2)
            .ThenByDescending(entity => entity.StartsAt)
            .ThenByDescending(entity => entity.Id);

        // Total count, open count, and page items all run in one SQL command.
        return await visible
            .GroupBy(_ => 1)
            .Select(group => new ExamPagination
            {
                AllItemsCount = group.Count(),
                OpenExamsCount = group.Count(exam =>
                    exam.Status == ExamStatus.Published &&
                    exam.StartsAt <= now &&
                    exam.Deadline > now),
                Items = ordered
                    .Skip(skip)
                    .Take(size)
                    .ToArray()
            })
            .AsSingleQuery()
            .SingleOrDefaultAsync(cancellationToken)
            ?? new ExamPagination { Items = [], AllItemsCount = 0, OpenExamsCount = 0 };
    }

    private static IQueryable<ExamDTO> Project(IQueryable<Exam> query)
    {
        return query.Select(exam => new ExamDTO
        {
            Id = exam.Id,
            Version = exam.Version,
            SectionId = exam.SectionId,
            InstructorId = exam.Section!.InstructorId,
            Title = exam.Title,
            Instructions = exam.Instructions,
            StartsAt = exam.StartsAt,
            Deadline = exam.Deadline,
            DurationMinutes = exam.DurationMinutes,
            Status = exam.Status,
            CourseName = exam.Section.Course!.Name,
            SectionName = exam.Section.Name,
            TotalMark = exam.Questions.Sum(question => (decimal?)question.MaxScore) ?? 0m,
            QuestionsCount = exam.Questions.Count()
        });
    }

    private IQueryable<Exam> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.Exams.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.SectionId == parentId.Value);

        return query;
    }
}
