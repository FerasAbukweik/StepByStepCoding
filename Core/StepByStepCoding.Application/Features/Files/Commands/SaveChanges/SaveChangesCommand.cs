using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.DTOs.Realtime;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Files.Commands.SaveChanges;

public sealed class SaveChangesCommand : IRequest<CodeChangesDTO>, IInvalidateCache
{
    public required Guid FileId { get; set; }

    public string? FileName { get; init; }

    public ProgrammingLanguage? Language { get; init; }

    public required Guid BatchId { get; set; }
    public required long BaseRevision { get; set; }
    public required IReadOnlyList<CodeChangeSet> ChangeSets { get; set; }

    public IEnumerable<string> Groups => CacheGroups.File.ItemAndLists(FileId);
}
