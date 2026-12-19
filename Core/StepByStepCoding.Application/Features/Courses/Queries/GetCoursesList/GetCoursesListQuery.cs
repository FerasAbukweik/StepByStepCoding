using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Queries.GetCoursesList;

public sealed class GetCoursesListQuery : PageRequestDTO, IRequest<Pagination<CourseDTO>>, ICacheable
{
    public string GroupName => CacheGroups.Course.List;

    public string Key() => $"page={Page}:size={PageSize}";
}
