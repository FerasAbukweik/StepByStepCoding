using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Sections.Commands.CreateSection;
using StepByStepCoding.Application.Features.Sections.Commands.DeleteSection;
using StepByStepCoding.Application.Features.Sections.Commands.UpdateSection;
using StepByStepCoding.Application.Features.Sections.DTOs;
using StepByStepCoding.Application.Features.Sections.Queries.GetSectionDetail;
using StepByStepCoding.Application.Features.Sections.Queries.GetSectionsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Sections;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/sections")]
public sealed class SectionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<SectionDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? courseId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSectionsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            CourseId = courseId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SectionDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetSectionDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateSection([FromBody] CreateSectionDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateSectionCommand
        {
            CourseId = request.CourseId,
            InstructorId = request.InstructorId,
            Name = request.Name,
            StartTime = request.StartTime,
            Days = request.Days
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateSection(Guid id, [FromBody] UpdateSectionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateSectionCommand
        {
            Id = id,
            Version = request.Version,
            InstructorId = request.InstructorId,
            Name = request.Name,
            StartTime = request.StartTime,
            Days = request.Days
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteSection(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteSectionCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }
}
