using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class ExamAttempt : AcademicEntity
{
    public Guid ExamId { get; private set; }

    public Guid StudentId { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public AttemptStatus Status { get; private set; }

    public Exam? Exam { get; private set; }

    public ICollection<Submission> Submissions { get; private set; } = [];

    private ExamAttempt() { }

    public ExamAttempt(Guid examId, Guid studentId, DateTimeOffset startedAt, DateTimeOffset expiresAt)
    {
        var errors = new List<string>();

        if (startedAt >= expiresAt)
            errors.Add("An attempt must have time remaining.");

        if (examId == Guid.Empty)
            errors.Add("ExamId is required.");

        if (studentId == Guid.Empty)
            errors.Add("StudentId is required.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        ExamId = examId;
        StudentId = studentId;
        StartedAt = startedAt.ToUniversalTime();
        ExpiresAt = expiresAt.ToUniversalTime();
        Status = AttemptStatus.InProgress;
    }

    public void RegisterSubmission(DateTimeOffset now, bool belongsToExam)
    {
        var exam = Exam ?? throw new InvalidOperationException("Load the exam before registering a submission.");
        var errors = new List<string>();

        if (!belongsToExam)
            errors.Add("The question does not belong to this attempt's exam.");

        if (exam.Status != ExamStatus.Published || now >= exam.Deadline)
            errors.Add("The exam is closed.");

        if (Status != AttemptStatus.InProgress || now < StartedAt || now >= ExpiresAt)
            errors.Add("This attempt is closed or expired.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        MarkChanged();
    }

    public void Finish(DateTimeOffset now)
    {
        if (Status != AttemptStatus.InProgress)
            throw new BusinessRuleException("This attempt has already finished.");

        Status = now >= ExpiresAt ? AttemptStatus.Expired : AttemptStatus.Submitted;
        MarkChanged();
    }
}
