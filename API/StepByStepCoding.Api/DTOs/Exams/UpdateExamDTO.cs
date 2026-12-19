using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.DTOs.Exams;

public sealed class UpdateExamDTO
{
    public required Guid Version { get; set; }

    [MaxLength(250)]
    public string? Title { get; set; }

    [MaxLength(8000)]
    public string? Instructions
    {
        get;
        // An omitted field stays null. Explicit null clears the stored text.
        set => field = value ?? string.Empty;
    }

    public DateTimeOffset? StartsAt { get; set; }

    public DateTimeOffset? Deadline { get; set; }

    public int? DurationMinutes { get; set; }
}
