using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Queries.GetCourseDetail;

public sealed class GetCourseDetailQuery : IRequest<CourseDTO>, ICacheable
{
    public required Guid Id { get; set; }

    public string GroupName => CacheGroups.Course.Item(Id);

    public string Key() => "detail";
}
