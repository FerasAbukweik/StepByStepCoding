using StepByStepCoding.Application.Features.ExamQuestions.DTOs;

namespace StepByStepCoding.DTOs.ExamQuestions;

public sealed class CreateExamQuestionsDTO
{
    public required Guid ExamId { get; init; }

    public required IReadOnlyList<ExamQuestionInputDTO> Questions { get; init; }
}
