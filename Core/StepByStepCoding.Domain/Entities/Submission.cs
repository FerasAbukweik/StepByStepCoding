using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Submission : AcademicEntity
{
    public Guid AttemptId { get; private set; }

    public Guid QuestionId { get; private set; }

    public string SubmittedCode { get; private set; } = null!;

    public ProgrammingLanguage Language { get; private set; }

    public DateTimeOffset SubmittedAt { get; private set; }

    public decimal? Score { get; private set; }

    public string? Feedback { get; private set; }

    public Guid? ReviewedBy { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    public ExamAttempt? Attempt { get; private set; }

    public ExamQuestion? Question { get; private set; }

    private Submission() { }

    public Submission(Guid attemptId, Guid questionId, string submittedCode, ProgrammingLanguage language, DateTimeOffset submittedAt)
    {
        var errors = new List<string>();

        if (!Enum.IsDefined(language))
            errors.Add("Unsupported programming language.");

        if (attemptId == Guid.Empty)
            errors.Add("AttemptId is required.");

        if (questionId == Guid.Empty)
            errors.Add("QuestionId is required.");

        if (string.IsNullOrWhiteSpace(submittedCode) || submittedCode.Length > 100000)
            errors.Add("Code is required and must not exceed 100000 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        AttemptId = attemptId;
        QuestionId = questionId;
        SubmittedCode = submittedCode;
        Language = language;
        SubmittedAt = submittedAt.ToUniversalTime();
    }

    public void Grade(decimal score, decimal maxScore, string? feedback, Guid reviewedBy, DateTimeOffset reviewedAt)
    {
        var errors = new List<string>();

        if (score is < 0 or > 10000 || decimal.Round(score, 2) != score)
            errors.Add("Scores must be within range and have at most two decimal places.");

        if (score > maxScore)
            errors.Add("The mark cannot exceed the question's maximum score.");

        if (reviewedAt < SubmittedAt)
            errors.Add("A review cannot precede submission.");

        if (reviewedBy == Guid.Empty)
            errors.Add("ReviewedBy is required.");

        var normalizedFeedback = string.IsNullOrWhiteSpace(feedback) ? null : feedback.Trim();
        if (normalizedFeedback?.Length > 8000)
            errors.Add("Feedback must not exceed 8000 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        ReviewedBy = reviewedBy;
        Feedback = normalizedFeedback;
        Score = score;
        ReviewedAt = reviewedAt.ToUniversalTime();
        MarkChanged();
    }
}
