using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Section : AcademicEntity
{
    public Guid CourseId { get; private set; }

    public Guid InstructorId { get; private set; }

    public string Name { get; private set; } = null!;

    public Course? Course { get; private set; }

    public ICollection<Enrollment> Enrollments { get; private set; } = [];

    public ICollection<Lecture> Lectures { get; private set; } = [];

    public ICollection<Exam> Exams { get; private set; } = [];

    private Section() { }

    public Section(Guid courseId, Guid instructorId, string name)
    {
        Apply(courseId, instructorId, name);
    }

    public void Update(Guid instructorId, string name)
    {
        Apply(CourseId, instructorId, name);
        MarkChanged();
    }

    private void Apply(Guid courseId, Guid instructorId, string name)
    {
        var errors = new List<string>();

        if (courseId == Guid.Empty)
            errors.Add("CourseId is required.");

        if (instructorId == Guid.Empty)
            errors.Add("InstructorId is required.");

        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            errors.Add("Name is required and must not exceed 150 characters.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        CourseId = courseId;
        InstructorId = instructorId;
        Name = name.Trim();
    }
}
