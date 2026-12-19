using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Enrollments.Commands.CreateEnrollment;
using StepByStepCoding.Application.Features.Enrollments.Commands.DeleteEnrollment;
using StepByStepCoding.Application.Features.Enrollments.Commands.UpdateEnrollment;
using StepByStepCoding.Application.Features.Enrollments.DTOs;
using StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentDetail;
using StepByStepCoding.Application.Features.Enrollments.Queries.GetEnrollmentsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Enrollments;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/enrollments")]
public sealed class EnrollmentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<EnrollmentDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? sectionId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEnrollmentsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            SectionId = sectionId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EnrollmentDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetEnrollmentDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateEnrollmentCommand
        {
            SectionId = request.SectionId,
            StudentId = request.StudentId
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateEnrollment(Guid id, [FromBody] UpdateEnrollmentDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateEnrollmentCommand
        {
            Id = id,
            Version = request.Version,
            Active = request.Active
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEnrollment(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteEnrollmentCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }
}
