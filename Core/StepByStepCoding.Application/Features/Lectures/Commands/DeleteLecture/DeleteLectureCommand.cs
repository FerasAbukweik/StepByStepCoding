using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Lectures.Commands.DeleteLecture;

public sealed class DeleteLectureCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    internal Guid? DeletedFileId { get; set; }

    public IEnumerable<string> Groups => DeletedFileId is Guid id
        ? [.. CacheGroups.Lecture.ItemAndLists(Id), .. CacheGroups.File.ItemAndLists(id)]
        : CacheGroups.Lecture.ItemAndLists(Id);
}
