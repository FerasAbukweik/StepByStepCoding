namespace StepByStepCoding.Domain.Common;

public abstract class AcademicEntity : Auditable
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid Version { get; private set; } = Guid.NewGuid();

    protected void MarkChanged() => Version = Guid.NewGuid();
}
