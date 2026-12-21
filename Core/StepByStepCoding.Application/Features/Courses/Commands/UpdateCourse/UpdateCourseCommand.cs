using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Commands.UpdateCourse;

public sealed class UpdateCourseCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public string? Name { get; set; }

    public IEnumerable<string> Groups =>
    [
        .. CacheGroups.Course.ItemAndLists(Id),
        CacheGroups.Section.All,
        CacheGroups.Lecture.All,
        CacheGroups.Exam.All
    ];
}
