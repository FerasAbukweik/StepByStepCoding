using System.Linq.Expressions;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.Contracts.Repositories;

public interface IExamQuestionRepository : IRepository<ExamQuestion>
{
    Task<ExamQuestion?> GetForManagementAsync(
        Guid id,
        AcademicReadScope scope,
        bool tracking,
        Expression<Func<ExamQuestion, object?>>?[]? include = null,
        CancellationToken ct = default);

    Task<ExamQuestionDTO?> GetVisibleAsync(Guid id, AcademicReadScope scope, CancellationToken ct = default);

    Task<Pagination<ExamQuestionDTO>> GetPage(AcademicReadScope scope, Guid? parentId, PageRequestDTO page, CancellationToken cancellationToken = default);
}
