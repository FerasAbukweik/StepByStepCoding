using System.ComponentModel.DataAnnotations;

namespace StepByStepCoding.Security.DTOs.Auth;

public class LoginDTO
{
    [Required, MaxLength(256)]
    public required string StudentId { get; set; }

    [Required, MaxLength(128)]
    public required string Password { get; set; }
}
