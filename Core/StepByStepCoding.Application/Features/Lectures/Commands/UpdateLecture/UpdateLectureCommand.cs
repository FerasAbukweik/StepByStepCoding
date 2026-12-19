using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;

public sealed class UpdateLectureCommand : IRequest, IInvalidateCache
{
    public Guid? FileId { get; set; }

    public Guid? FileVersion { get; set; }

    public string? FileName { get; set; }

    public ProgrammingLanguage? Language { get; set; }

    public string? InitialCode { get; set; }

    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public string? Title { get; set; }

    public DateTimeOffset? ScheduledStart { get; set; }

    public IEnumerable<string> Groups => FileId is Guid id
        ? [.. CacheGroups.Lecture.ItemAndLists(Id), .. CacheGroups.File.ItemAndLists(id)]
        : FileName is not null
            ? [.. CacheGroups.Lecture.ItemAndLists(Id), CacheGroups.File.List]
            : CacheGroups.Lecture.ItemAndLists(Id);
}
