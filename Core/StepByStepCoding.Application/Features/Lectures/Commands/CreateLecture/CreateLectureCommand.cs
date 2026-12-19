using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Lectures.Commands.CreateLecture;

public sealed class CreateLectureCommand : IRequest<Guid>, IInvalidateCache
{
    public string? FileName { get; set; }

    public ProgrammingLanguage Language { get; set; } = ProgrammingLanguage.Cpp;

    public required Guid SectionId { get; set; }

    public required string Title { get; set; }

    public required DateTimeOffset ScheduledStart { get; set; }

    public IEnumerable<string> Groups => FileName is null
        ? [CacheGroups.Lecture.List]
        : [CacheGroups.Lecture.List, CacheGroups.File.List];
}
