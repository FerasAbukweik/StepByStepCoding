using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.DTOs.ExamQuestions;

public sealed class UpdateExamQuestionDTO
{
    public required Guid ExamId { get; set; }

    public required Guid Version { get; set; }

    [MaxLength(250)]
    public string? Title { get; set; }

    [MaxLength(20000)]
    public string? Description { get; set; }

    [MaxLength(1024)]
    public string? ImagePath
    {
        get;
        // An omitted field stays null. Explicit null clears the stored text.
        set => field = value ?? string.Empty;
    }

    public decimal? MaxScore { get; set; }

    public int? DisplayOrder { get; set; }
}
