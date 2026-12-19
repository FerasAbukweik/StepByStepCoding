using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Courses.Commands.CreateCourse;

public sealed class CreateCourseCommand : IRequest<Guid>, IInvalidateCache
{
    public required string Name { get; set; }

    public IEnumerable<string> Groups => [CacheGroups.Course.List];
}
