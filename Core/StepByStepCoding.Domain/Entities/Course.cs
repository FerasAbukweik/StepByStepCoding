using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Domain.Entities;

public sealed class Course : AcademicEntity
{
    public string Name { get; private set; } = null!;

    public ICollection<Section> Sections { get; private set; } = [];

    private Course() { }

    public Course(string name)
    {
        Name = ValidateName(name);
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            throw new BusinessRuleException("Name is required and must not exceed 150 characters.");

        return name.Trim();
    }

    public void Update(string name)
    {
        Name = ValidateName(name);
        MarkChanged();
    }
}
