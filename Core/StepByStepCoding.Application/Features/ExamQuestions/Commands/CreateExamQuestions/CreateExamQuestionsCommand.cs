using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.CreateExamQuestions;

public sealed class CreateExamQuestionsCommand : IRequest<Guid[]>, IInvalidateCache
{
    public required Guid ExamId { get; init; }

    public required IReadOnlyList<ExamQuestionInputDTO> Questions { get; init; }

    public IEnumerable<string> Groups => CacheGroups.Exam.ItemAndLists(ExamId);
}
