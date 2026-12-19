using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Commands.DeleteCourse;

public sealed class DeleteCourseCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Course.ItemAndLists(Id);
}
