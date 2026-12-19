using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Domain.Entities;

public sealed class WorkspaceFile : CodeFile
{
    public Guid UserId { get; private set; }

    private WorkspaceFile() { }

    public WorkspaceFile(Guid userId)
    {
        var errors = new List<string>();

        if (userId == Guid.Empty)
            errors.Add("UserId is required.");

        Apply(errors, "main.cpp", ProgrammingLanguage.Cpp, "");
        UserId = userId;
    }
}
