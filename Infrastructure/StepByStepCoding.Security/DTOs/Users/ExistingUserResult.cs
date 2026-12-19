namespace StepByStepCoding.Security.DTOs.Users;

public sealed class ExistingUserResult
{
    public bool EmailUsed { get; init; }

    public bool StudentIdUsed { get; init; }
}
