using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;

public sealed class UpdateSectionCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public Guid? InstructorId { get; set; }

    public string? Name { get; set; }

    public IEnumerable<string> Groups => InstructorId.HasValue
        ? [.. CacheGroups.Section.ItemAndLists(Id), CacheGroups.Exam.All]
        : CacheGroups.Section.ItemAndLists(Id);
}
