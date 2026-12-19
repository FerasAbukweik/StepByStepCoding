using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Exams.Commands.CloseExam;
using StepByStepCoding.Application.Features.Exams.Commands.CreateExam;
using StepByStepCoding.Application.Features.Exams.Commands.DeleteExam;
using StepByStepCoding.Application.Features.Exams.Commands.PublishExam;
using StepByStepCoding.Application.Features.Exams.Commands.UpdateExam;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Features.Exams.Queries.GetExamDetail;
using StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs;
using StepByStepCoding.DTOs.Exams;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/exams")]
public sealed class ExamsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<ExamDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? sectionId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExamsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            SectionId = sectionId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExamDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetExamDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateExam([FromBody] CreateExamDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateExamCommand
        {
            SectionId = request.SectionId,
            Title = request.Title,
            Instructions = request.Instructions,
            StartsAt = request.StartsAt,
            Deadline = request.Deadline,
            DurationMinutes = request.DurationMinutes
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateExam(Guid id, [FromBody] UpdateExamDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateExamCommand
        {
            Id = id,
            Version = request.Version,
            Title = request.Title,
            Instructions = request.Instructions,
            StartsAt = request.StartsAt,
            Deadline = request.Deadline,
            DurationMinutes = request.DurationMinutes
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteExam(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteExamCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> PublishExam(Guid id, [FromBody] VersionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new PublishExamCommand
        {
            Id = id,
            Version = request.Version
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> CloseExam(Guid id, [FromBody] VersionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new CloseExamCommand
        {
            Id = id,
            Version = request.Version
        }, cancellationToken);

        return NoContent();
    }
}
