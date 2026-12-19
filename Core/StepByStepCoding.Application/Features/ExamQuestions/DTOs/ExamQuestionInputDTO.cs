namespace StepByStepCoding.Application.Features.ExamQuestions.DTOs;

public sealed class ExamQuestionInputDTO
{
    public required string Title { get; init; }

    public required string Description { get; init; }

    public string? ImagePath { get; init; }

    public required decimal MaxScore { get; init; }

    public required int DisplayOrder { get; init; }
}
