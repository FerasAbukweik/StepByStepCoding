using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.DeleteExamQuestion;

public sealed class DeleteExamQuestionCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid Version { get; set; }

    internal Guid ExamId { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Exam.ItemAndLists(ExamId);
}
