using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Lectures.Commands.CreateLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.DeleteLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.EndLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.StartLecture;
using StepByStepCoding.Application.Features.Lectures.Commands.UpdateLecture;
using StepByStepCoding.Application.Features.Lectures.DTOs;
using StepByStepCoding.Application.Features.Lectures.Queries.GetLectureDetail;
using StepByStepCoding.Application.Features.Lectures.Queries.GetLecturesList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs;
using StepByStepCoding.DTOs.Lectures;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/lectures")]
public sealed class LecturesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<LectureDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? sectionId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLecturesListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            SectionId = sectionId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LectureDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetLectureDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateLecture([FromBody] CreateLectureDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateLectureCommand
        {
            FileName = request.FileName,
            Language = request.Language,
            SectionId = request.SectionId,
            Title = request.Title,
            ScheduledStart = request.ScheduledStart
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateLecture(Guid id, [FromBody] UpdateLectureDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateLectureCommand
        {
            FileId = request.FileId,
            FileVersion = request.FileVersion,
            FileName = request.FileName,
            Language = request.Language,
            InitialCode = request.InitialCode,
            Id = id,
            Version = request.Version,
            Title = request.Title,
            ScheduledStart = request.ScheduledStart
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLecture(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteLectureCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> StartLecture(Guid id, [FromBody] VersionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new StartLectureCommand
        {
            Id = id,
            Version = request.Version
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/end")]
    public async Task<IActionResult> EndLecture(Guid id, [FromBody] VersionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new EndLectureCommand
        {
            Id = id,
            Version = request.Version
        }, cancellationToken);

        return NoContent();
    }
}
