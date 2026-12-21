using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;

public sealed class GetExamsListQueryHandler(
    IExamRepository repository,
    ISectionRepository sections,
    IAcademicAccess access)
    : IHandler<GetExamsListQuery, ExamPagination>,
      ICacheValidator<GetExamsListQuery, ExamPagination>
{
    public Task<ExamPagination> Handle(GetExamsListQuery request, CancellationToken cancellationToken)
    {
        return repository.GetPage(access.CurrentScope(), request.SectionId, request, cancellationToken);
    }

    public Task<bool> CanUseAsync(GetExamsListQuery request, ExamPagination cached, CancellationToken ct)
    {
        var scope = access.CurrentScope();

        if (scope.Role == UserRole.Admin)
            return Task.FromResult(true);

        return request.SectionId is Guid id
            ? sections.CanReadAsync(id, scope, ct)
            : Task.FromResult(false);
    }

    // A caller without access also receives an empty page. Never share that result.
    public bool CanStore(ExamPagination response) => response.Items.Length > 0;
}
