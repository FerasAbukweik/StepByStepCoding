using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Results;

namespace StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;

internal static class SectionDTOExtensionMethods
{
    public static SectionDTO ToDTO(this SectionResult entity, string instructorName)
    {
        return new SectionDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            CourseId = entity.CourseId,
            InstructorId = entity.InstructorId,
            Name = entity.Name,
            StartTime = entity.StartTime,
            Days = entity.Days,
            CourseName = entity.CourseName,
            InstructorName = instructorName,
            HasLiveLecture = entity.HasLiveLecture
        };
    }
}
