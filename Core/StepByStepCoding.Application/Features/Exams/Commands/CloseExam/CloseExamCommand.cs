using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Exams.Commands.CloseExam;

public sealed class CloseExamCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Exam.ItemAndLists(Id);
}
