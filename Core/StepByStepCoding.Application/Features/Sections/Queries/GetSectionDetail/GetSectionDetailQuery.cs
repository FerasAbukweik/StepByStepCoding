using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Queries.GetSectionDetail;

public sealed class GetSectionDetailQuery : IRequest<SectionDTO>, ICacheable
{
    public required Guid Id { get; set; }

    public string GroupName => CacheGroups.Section.Item(Id);

    public string Key() => "detail";

    public bool AdminOnly => false;
}
