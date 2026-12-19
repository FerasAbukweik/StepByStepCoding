using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.Security.DTOs.Account;

public sealed class ChangePasswordDTO
{
    [Required, MaxLength(128)]
    public required string CurrentPassword { get; init; }

    [Required, MinLength(8), MaxLength(128)]
    public required string NewPassword { get; init; }
}
