using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.UpdateExam;

public sealed class UpdateExamCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public string? Title { get; set; }

    public string? Instructions { get; set; }

    public DateTimeOffset? StartsAt { get; set; }

    public DateTimeOffset? Deadline { get; set; }

    public int? DurationMinutes { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Exam.ItemAndLists(Id);
}
