using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Queries.GetLectureDetail;

public sealed class GetLectureDetailQuery : IRequest<LectureDTO>, ICacheable
{
    public required Guid Id { get; set; }

    public string GroupName => CacheGroups.Lecture.Item(Id);

    public string Key() => "detail";
}
