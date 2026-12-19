using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Sections.Commands.CreateSection;

public sealed class CreateSectionCommand : IRequest<Guid>, IInvalidateCache
{
    public required Guid CourseId { get; set; }

    public required Guid InstructorId { get; set; }

    public required string Name { get; set; }

    public IEnumerable<string> Groups => [CacheGroups.Section.List];
}
