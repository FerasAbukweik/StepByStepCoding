using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLecturesList;

public sealed class GetLecturesListQuery : PageRequestDTO, IRequest<Pagination<LectureDTO>>, ICacheable
{
    public Guid? SectionId { get; set; }

    public string GroupName => CacheGroups.Lecture.List;

    public string Key() => $"section={SectionId}:page={Page}:size={PageSize}";

    public bool AdminOnly => SectionId is null;
}
