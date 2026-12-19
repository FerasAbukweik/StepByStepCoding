using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Lecture : AcademicEntity
{
    public Guid SectionId { get; private set; }

    public string Title { get; private set; } = null!;

    public DateTimeOffset ScheduledStart { get; private set; }

    public DateTimeOffset? StartedAt { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public LectureStatus Status { get; private set; }

    public Section? Section { get; private set; }

    public LectureFile? File { get; private set; }

    private Lecture() { }

    public Lecture(Guid sectionId, string title, DateTimeOffset scheduledStart)
    {
        var errors = new List<string>();

        if (sectionId == Guid.Empty)
            errors.Add("SectionId is required.");

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 250)
            errors.Add("Title is required and must not exceed 250 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        SectionId = sectionId;
        Title = title.Trim();
        ScheduledStart = scheduledStart.ToUniversalTime();
        Status = LectureStatus.Scheduled;
    }

    public void EnsureCanDelete()
    {
        if (Status != LectureStatus.Scheduled)
            throw new BusinessRuleException("Only scheduled lectures can be deleted.");
    }

    public void RegisterFileChange()
    {
        if (Status == LectureStatus.Ended)
            throw new BusinessRuleException("Ended lecture files are read-only.");

        MarkChanged();
    }

    public void Update(string title, DateTimeOffset scheduledStart)
    {
        var errors = new List<string>();

        if (Status != LectureStatus.Scheduled)
            errors.Add("Only scheduled lectures can be edited.");

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 250)
            errors.Add("Title is required and must not exceed 250 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        Title = title.Trim();
        ScheduledStart = scheduledStart.ToUniversalTime();
        MarkChanged();
    }

    public void Start(DateTimeOffset now)
    {
        if (Status != LectureStatus.Scheduled)
            throw new BusinessRuleException("Only a scheduled lecture can be started.");

        StartedAt = now.ToUniversalTime();
        Status = LectureStatus.Live;
        MarkChanged();
    }

    public void End(DateTimeOffset now)
    {
        if (Status != LectureStatus.Live || StartedAt is null || now < StartedAt)
            throw new BusinessRuleException("Only a live lecture can be ended.");

        EndedAt = now.ToUniversalTime();
        Status = LectureStatus.Ended;
        MarkChanged();
    }
}
