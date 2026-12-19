using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Enrollment : AcademicEntity
{
    public Guid SectionId { get; private set; }

    public Guid StudentId { get; private set; }

    public EnrollmentStatus Status { get; private set; }

    public Section? Section { get; private set; }

    private Enrollment() { }

    public Enrollment(Guid sectionId, Guid studentId)
    {
        var errors = new List<string>();

        if (sectionId == Guid.Empty)
            errors.Add("SectionId is required.");

        if (studentId == Guid.Empty)
            errors.Add("StudentId is required.");

        if (errors.Count > 0)
            throw new BusinessRuleException(string.Join(" ", errors));

        SectionId = sectionId;
        StudentId = studentId;
        Status = EnrollmentStatus.Active;
    }

    public void Update(bool active)
    {
        Status = active ? EnrollmentStatus.Active : EnrollmentStatus.Inactive;
        MarkChanged();
    }
}
