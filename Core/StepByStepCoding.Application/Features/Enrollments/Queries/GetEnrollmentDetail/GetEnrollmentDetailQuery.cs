using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentDetail;

public sealed class GetEnrollmentDetailQuery : IRequest<EnrollmentDTO>
{
    public required Guid Id { get; set; }
}
