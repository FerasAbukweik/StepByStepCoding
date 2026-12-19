using System.ComponentModel.DataAnnotations;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.DTOs.Files;

public sealed class RunFileDTO
{
    public required ProgrammingLanguage Language { get; init; }

    [Required, MaxLength(250)]
    public required string FileName { get; init; }

    [Required(AllowEmptyStrings = true), MaxLength(100000)]
    public required string Code { get; init; }

    [Required(AllowEmptyStrings = true), MaxLength(10000)]
    public string Stdin { get; init; } = "";
}
