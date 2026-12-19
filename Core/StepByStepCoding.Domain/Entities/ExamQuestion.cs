using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class ExamQuestion : AcademicEntity
{
    public Guid ExamId { get; private set; }

    public string Title { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public string? ImagePath { get; private set; }

    public decimal MaxScore { get; private set; }

    public int DisplayOrder { get; private set; }

    public Exam? Exam { get; private set; }

    public ICollection<Submission> Submissions { get; private set; } = [];

    private ExamQuestion() { }

    public ExamQuestion(Guid examId, string title, string description, string? imagePath, decimal maxScore, int displayOrder)
    {
        ExamId = examId;
        Apply(title, description, imagePath, maxScore, displayOrder);
    }

    public void Update(string title, string description, string? imagePath, decimal maxScore, int displayOrder)
    {
        Apply(title, description, imagePath, maxScore, displayOrder);
        MarkChanged();
    }

    private void Apply(string title, string description, string? imagePath, decimal maxScore, int displayOrder)
    {
        var errors = new List<string>();

        if (ExamId == Guid.Empty)
            errors.Add("ExamId is required.");

        if (maxScore is <= 0 or > 10000 || decimal.Round(maxScore, 2) != maxScore)
            errors.Add("Scores must be within range and have at most two decimal places.");

        if (displayOrder is < 0 or > 1000)
            errors.Add("Display order must be between 0 and 1000.");

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 250)
            errors.Add("Title is required and must not exceed 250 characters.");

        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 20000)
            errors.Add("Description is required and must not exceed 20000 characters.");

        var normalizedPath = string.IsNullOrWhiteSpace(imagePath) ? null : imagePath.Trim();
        if (normalizedPath?.Length > 1024)
            errors.Add("ImagePath must not exceed 1024 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        Title = title.Trim();
        Description = description.Trim();
        ImagePath = normalizedPath;
        MaxScore = maxScore;
        DisplayOrder = displayOrder;
    }
}
