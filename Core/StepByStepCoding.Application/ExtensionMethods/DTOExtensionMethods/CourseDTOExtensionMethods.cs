using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;

internal static class CourseDTOExtensionMethods
{
    public static CourseDTO ToDTO(this Course entity)
    {
        return new CourseDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            Name = entity.Name
        };
    }
}
