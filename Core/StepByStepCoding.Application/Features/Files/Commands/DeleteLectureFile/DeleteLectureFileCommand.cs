using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Files.Commands.DeleteLectureFile;

public sealed class DeleteLectureFileCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    internal Guid? LectureId { get; set; }

    public IEnumerable<string> Groups => LectureId is Guid lectureId
        ? [.. CacheGroups.File.ItemAndLists(Id), .. CacheGroups.Lecture.ItemAndLists(lectureId)]
        : CacheGroups.File.ItemAndLists(Id);
}
