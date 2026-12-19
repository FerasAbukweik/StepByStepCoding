namespace StepByStepCoding.Security.DTOs.Account;

public sealed class UserDTO
{
    public Guid FileId { get; init; }

    public required Guid Id { get; init; }

    public required string FullName { get; init; }

    public required string Email { get; init; }

    public required string StudentId { get; init; }

    public required string Role { get; init; }
}
