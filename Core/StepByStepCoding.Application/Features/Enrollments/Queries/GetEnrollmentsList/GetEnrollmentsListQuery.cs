using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentsList;

public sealed class GetEnrollmentsListQuery : PageRequestDTO, IRequest<Pagination<EnrollmentDTO>>
{
    public Guid? SectionId { get; set; }
}
