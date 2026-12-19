using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Infrastructure.Repositories;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Persistence.Repositories;

public sealed class ExamQuestionRepository(ApplicationDbContext context) : Repository<ExamQuestion>(context), IExamQuestionRepository
{
    public Task<ExamQuestion?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<ExamQuestion, object?>>?[]? include = null,
        CancellationToken ct = default)
    {
        var query = context.ExamQuestions.VisibleTo(scope, forManagement: true)
            .ApplyIncludes(include);

        if (!tracking)
            query = query.AsNoTracking();

        return query.SingleOrDefaultAsync(entity => entity.Id == id, ct);
    }

    public Task<ExamQuestionDTO?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default)
        => Project(Visible(scope)).SingleOrDefaultAsync(entity => entity.Id == id, ct);

    public Task<Pagination<ExamQuestionDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default)
    {
        return Project(Visible(scope, parentId))
            .OrderBy(entity => entity.DisplayOrder)
            .ThenBy(entity => entity.Id)
            .ToPaginationAsync(page, cancellationToken);
    }

    private static IQueryable<ExamQuestionDTO> Project(IQueryable<ExamQuestion> query)
    {
        return query.Select(entity => new ExamQuestionDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            ExamId = entity.ExamId,
            Title = entity.Title,
            Description = entity.Description,
            ImagePath = entity.ImagePath,
            MaxScore = entity.MaxScore,
            DisplayOrder = entity.DisplayOrder
        });
    }

    private IQueryable<ExamQuestion> Visible(AcademicReadScope scope, Guid? parentId = null)
    {
        var query = context.ExamQuestions.AsNoTracking().VisibleTo(scope);

        if (parentId.HasValue)
            query = query.Where(entity => entity.ExamId == parentId.Value);

        return query;
    }
}
