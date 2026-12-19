using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Exam : AcademicEntity
{
    public Guid SectionId { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Instructions { get; private set; }

    public DateTimeOffset StartsAt { get; private set; }

    public DateTimeOffset Deadline { get; private set; }

    public int DurationMinutes { get; private set; }

    public ExamStatus Status { get; private set; }

    public Section? Section { get; private set; }

    public ICollection<ExamQuestion> Questions { get; private set; } = [];

    public ICollection<ExamAttempt> Attempts { get; private set; } = [];

    private Exam() { }

    public Exam(Guid sectionId, string title, string? instructions, DateTimeOffset startsAt, DateTimeOffset deadline, int durationMinutes)
    {
        SectionId = sectionId;
        Status = ExamStatus.Draft;
        Apply(title, instructions, startsAt, deadline, durationMinutes);
    }

    public void RegisterQuestionChange()
    {
        EnsureDraft();
        MarkChanged();
    }

    public void Update(string title, string? instructions, DateTimeOffset startsAt, DateTimeOffset deadline, int durationMinutes)
    {
        Apply(title, instructions, startsAt, deadline, durationMinutes);
        MarkChanged();
    }

    private const string DraftRequired = "Only draft exams and their questions can be edited.";

    public void EnsureDraft()
    {
        if (Status != ExamStatus.Draft)
            throw new BusinessRuleException(DraftRequired);
    }

    public ExamAttempt StartAttempt(Guid studentId, DateTimeOffset now)
    {
        if (Status != ExamStatus.Published || now < StartsAt || now >= Deadline)
            throw new BusinessRuleException("The exam is not open for attempts.");

        var expiresAt = now.AddMinutes(DurationMinutes);

        return new ExamAttempt(Id, studentId, now, expiresAt > Deadline ? Deadline : expiresAt);
    }

    public void Publish(int questionCount, DateTimeOffset now)
    {
        var errors = new List<string>();

        if (Status != ExamStatus.Draft)
            errors.Add(DraftRequired);

        if (Deadline <= now)
            errors.Add("An expired exam cannot be published.");

        if (questionCount <= 0)
            errors.Add("An exam must contain at least one question before publishing.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        Status = ExamStatus.Published;
        MarkChanged();
    }

    public void Close()
    {
        if (Status != ExamStatus.Published)
            throw new BusinessRuleException("Only a published exam can be closed.");

        Status = ExamStatus.Closed;
        MarkChanged();
    }

    private void Apply(string title, string? instructions, DateTimeOffset startsAt, DateTimeOffset deadline, int durationMinutes)
    {
        var errors = new List<string>();

        if (SectionId == Guid.Empty)
            errors.Add("SectionId is required.");

        if (Status != ExamStatus.Draft)
            errors.Add(DraftRequired);

        if (startsAt >= deadline)
            errors.Add("The exam deadline must follow its start.");

        if (durationMinutes is < 1 or > 1440)
            errors.Add("Exam duration must be between 1 and 1440 minutes.");

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 250)
            errors.Add("Title is required and must not exceed 250 characters.");

        var normalizedInstructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim();
        if (normalizedInstructions?.Length > 8000)
            errors.Add("Instructions must not exceed 8000 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        Title = title.Trim();
        Instructions = normalizedInstructions;
        StartsAt = startsAt.ToUniversalTime();
        Deadline = deadline.ToUniversalTime();
        DurationMinutes = durationMinutes;
    }
}
