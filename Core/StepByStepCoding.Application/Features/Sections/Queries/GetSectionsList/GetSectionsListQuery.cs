using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Queries.GetSectionsList;

public sealed class GetSectionsListQuery : PageRequestDTO, IRequest<Pagination<SectionDTO>>, ICacheable
{
    public Guid? CourseId { get; set; }

    public string GroupName => CacheGroups.Section.List;

    public string Key() => $"course={CourseId}:page={Page}:size={PageSize}";
}
