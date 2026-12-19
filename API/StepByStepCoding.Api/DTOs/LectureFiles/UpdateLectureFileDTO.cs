using System.ComponentModel.DataAnnotations;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.DTOs.LectureFiles;

public sealed class UpdateLectureFileDTO
{
    public required Guid Version { get; set; }

    [MaxLength(250)]
    public string? FileName { get; set; }

    public ProgrammingLanguage? Language { get; set; }

    [MaxLength(100000)]
    public string? SavedContent { get; set; }
}
