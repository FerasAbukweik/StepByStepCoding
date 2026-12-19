using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.CreateLectureFile;

public sealed class CreateLectureFileCommand : IRequest<Guid>, IInvalidateCache
{
    public required Guid LectureId { get; set; }

    public required string FileName { get; set; }

    public required ProgrammingLanguage Language { get; set; }

    public IEnumerable<string> Groups => [CacheGroups.File.List, .. CacheGroups.Lecture.ItemAndLists(LectureId)];
}
