using System.ComponentModel.DataAnnotations;
using StepByStepCoding.Application.Enums;

namespace StepByStepCoding.Security.DTOs.Auth;

public class SignupDTO
{
    [Required, MaxLength(250)]
    public required string FullName { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    public required string Email { get; set; }

    [Required, MaxLength(256)]
    public required string StudentId { get; set; }

    [Required, MinLength(8), MaxLength(128)]
    public required string Password { get; set; }

    [EnumDataType(typeof(UserRole))]
    public required UserRole Role { get; set; }
}
