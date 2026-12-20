using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLecturesList;

public sealed class GetLecturesListQueryHandler(
    ILectureRepository repository,
    ISectionRepository sections,
    IAcademicAccess access,
    IUserDirectory userDirectory)
    : IHandler<GetLecturesListQuery, Pagination<LectureDTO>>,
      ICacheValidator<GetLecturesListQuery, Pagination<LectureDTO>>
{
    public async Task<Pagination<LectureDTO>> Handle(GetLecturesListQuery request, CancellationToken cancellationToken)
    {
        var result = await repository.GetPage(access.CurrentScope(), request.SectionId, request, cancellationToken);

        var instructorIds = result.Items.Select(l => l.InstructorId);

        var instructorNames = await userDirectory.GetNames(instructorIds, cancellationToken);

        for(int i=0; i<result.Items.Length; i++)
        {
            result.Items[i].InstructorName = instructorNames[result.Items[i].InstructorId];
        }

        return result;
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
