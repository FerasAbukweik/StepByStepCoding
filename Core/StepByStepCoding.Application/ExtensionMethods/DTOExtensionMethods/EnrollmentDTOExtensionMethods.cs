using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;

internal static class EnrollmentDTOExtensionMethods
{
    public static EnrollmentDTO ToDTO(this Enrollment entity, string studentName)
    {
        return new EnrollmentDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            SectionId = entity.SectionId,
            StudentId = entity.StudentId,
            StudentName = studentName,
            Status = entity.Status
        };
    }
}
