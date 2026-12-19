using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;
using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Queries.GetSectionsList;

public sealed class GetSectionsListQueryHandler(
    ISectionRepository repository,
    IAcademicAccess access,
    IUserDirectory users)
    : IHandler<GetSectionsListQuery, Pagination<SectionDTO>>
{
    public async Task<Pagination<SectionDTO>> Handle(GetSectionsListQuery request, CancellationToken cancellationToken)
    {
        var scope = access.CurrentScope();

        var result = await repository.GetPage(scope, request.CourseId, request, cancellationToken);
        var names = await users.GetNames(result.Items.Select(entity => entity.InstructorId), cancellationToken);

        return new Pagination<SectionDTO>
        {
            Items = result.Items.Select(entity => entity.ToDTO(names.GetValueOrDefault(entity.InstructorId, "Instructor"))).ToArray(),
            AllItemsCount = result.AllItemsCount
        };
    }
}
