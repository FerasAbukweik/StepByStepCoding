using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.EndLecture;

public sealed class EndLectureCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public IEnumerable<string> Groups => [.. CacheGroups.Lecture.ItemAndLists(Id), CacheGroups.Section.All];
}
