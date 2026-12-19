using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;

public sealed class UpdateExamQuestionCommand : IRequest, IInvalidateCache
{
    public required Guid Id { get; set; }

    public required Guid ExamId { get; set; }

    public required Guid Version { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    public decimal? MaxScore { get; set; }

    public int? DisplayOrder { get; set; }

    public IEnumerable<string> Groups => CacheGroups.Exam.ItemAndLists(ExamId);
}
