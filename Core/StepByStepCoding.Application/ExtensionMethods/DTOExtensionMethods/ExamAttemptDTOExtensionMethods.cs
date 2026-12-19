using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Application.ExtensionMethods.DTOExtensionMethods;

internal static class ExamAttemptDTOExtensionMethods
{
    public static ExamAttemptDTO ToDTO(this ExamAttempt entity, string studentName)
    {
        return new ExamAttemptDTO
        {
            Id = entity.Id,
            Version = entity.Version,
            ExamId = entity.ExamId,
            StudentId = entity.StudentId,
            StudentName = studentName,
            StartedAt = entity.StartedAt,
            ExpiresAt = entity.ExpiresAt,
            Status = entity.Status
        };
    }
}
