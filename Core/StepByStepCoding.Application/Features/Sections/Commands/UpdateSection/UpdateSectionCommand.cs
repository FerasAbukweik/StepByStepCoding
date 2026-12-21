using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;

public sealed class UpdateSectionCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public Guid? InstructorId { get; set; }

    public string? Name { get; set; }

    public TimeOnly? StartTime { get; set; }

    public IReadOnlyList<DaysEnum>? Days { get; set; }

    public IEnumerable<string> Groups
    {
        get
        {
            foreach (var group in CacheGroups.Section.ItemAndLists(Id))
                yield return group;

            if (InstructorId.HasValue)
            {
                yield return CacheGroups.Lecture.All;
                yield return CacheGroups.Exam.All;
            }
            else if (Name is not null)
            {
                yield return CacheGroups.Exam.All;
            }
        }
    }
}
