using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;

public sealed class UpdateLectureFileCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public string? FileName { get; set; }

    public ProgrammingLanguage? Language { get; set; }

    public string? SavedContent { get; set; }

    internal Guid? LectureId { get; set; }

    public IEnumerable<string> Groups => LectureId is Guid lectureId
        ? [.. CacheGroups.File.ItemAndLists(Id), .. CacheGroups.Lecture.ItemAndLists(lectureId)]
        : CacheGroups.File.ItemAndLists(Id);
}
