using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLecturesList;

public sealed class GetLecturesListQueryHandler(
    ILectureRepository repository,
    ISectionRepository sections,
    IAcademicAccess access)
    : IHandler<GetLecturesListQuery, Pagination<LectureDTO>>,
      ICacheValidator<GetLecturesListQuery, Pagination<LectureDTO>>
{
    public Task<Pagination<LectureDTO>> Handle(GetLecturesListQuery request, CancellationToken cancellationToken)
    {
        return repository.GetPage(access.CurrentScope(), request.SectionId, request, cancellationToken);
    }

    public Task<bool> CanUseAsync(GetLecturesListQuery request, Pagination<LectureDTO> cached, CancellationToken ct)
    {
        var scope = access.CurrentScope();

        if (scope.Role == UserRole.Admin)
            return Task.FromResult(true);

        return request.SectionId is Guid id
            ? sections.CanReadAsync(id, scope, ct)
            : Task.FromResult(false);
    }

    // A caller without access also receives an empty page. Never share that result.
    public bool CanStore(Pagination<LectureDTO> response) => response.Items.Length > 0;
}
