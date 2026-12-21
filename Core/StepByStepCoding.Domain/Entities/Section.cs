using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Section : AcademicEntity
{
    public Guid CourseId { get; private set; }

    public Guid InstructorId { get; private set; }

    public string Name { get; private set; } = null!;

    public TimeOnly StartTime { get; private set; }

    public IReadOnlyList<DaysEnum> Days { get; private set; } = [];

    public Course? Course { get; private set; }

    public ICollection<Enrollment> Enrollments { get; private set; } = [];

    public ICollection<Lecture> Lectures { get; private set; } = [];

    public ICollection<Exam> Exams { get; private set; } = [];

    private Section() { }

    public Section(Guid courseId, Guid instructorId, string name, TimeOnly startTime, IReadOnlyList<DaysEnum> days)
    {
        Apply(courseId, instructorId, name, startTime, days);
    }

    public void Update(Guid instructorId, string name, TimeOnly startTime, IReadOnlyList<DaysEnum> days)
    {
        Apply(CourseId, instructorId, name, startTime, days);
        MarkChanged();
    }

    private void Apply(Guid courseId, Guid instructorId, string name, TimeOnly startTime, IReadOnlyList<DaysEnum> days)
    {
        var errors = new List<string>();

        if (courseId == Guid.Empty)
            errors.Add("CourseId is required.");

        if (instructorId == Guid.Empty)
            errors.Add("InstructorId is required.");

        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            errors.Add("Name is required and must not exceed 150 characters.");

        if (days is null || days.Count == 0 || days.Any(day => !Enum.IsDefined(day)))
            errors.Add("At least one valid day is required.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        CourseId = courseId;
        InstructorId = instructorId;
        Name = name.Trim();
        StartTime = startTime;
        Days = days!.Distinct().OrderBy(day => day).ToArray();
    }
}
