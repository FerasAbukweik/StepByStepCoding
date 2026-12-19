using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Commands.DeleteSection;

public sealed class DeleteSectionCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Section.ItemAndLists(Id);
}
