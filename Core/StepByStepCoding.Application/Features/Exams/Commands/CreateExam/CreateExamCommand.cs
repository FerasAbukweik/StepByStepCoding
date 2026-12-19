using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.CreateExam;

public sealed class CreateExamCommand : IRequest<Guid>, IInvalidateCache
{
    public required Guid SectionId { get; set; }

    public required string Title { get; set; }

    public required string? Instructions { get; set; }

    public required DateTimeOffset StartsAt { get; set; }

    public required DateTimeOffset Deadline { get; set; }

    public required int DurationMinutes { get; set; }

    public IEnumerable<string> Groups => [CacheGroups.Exam.List];
}
