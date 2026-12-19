using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.ExamAttempts.Commands.FinishExamAttempt;
using StepByStepCoding.Application.Features.ExamAttempts.Commands.StartExamAttempt;
using StepByStepCoding.Application.Features.ExamAttempts.DTOs;
using StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptDetail;
using StepByStepCoding.Application.Features.ExamAttempts.Queries.GetExamAttemptsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs;
using StepByStepCoding.DTOs.ExamAttempts;
using StepByStepCoding.ExtensionMethods;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/examattempts")]
public sealed class ExamAttemptsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<ExamAttemptDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? examId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExamAttemptsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            ExamId = examId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExamAttemptDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetExamAttemptDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = nameof(UserRole.Student))]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> StartExamAttempt([FromBody] StartExamAttemptDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new StartExamAttemptCommand
        {
            ExamId = request.ExamId,
            StudentId = User.GetRequiredId()
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = nameof(UserRole.Student))]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/finish")]
    public async Task<IActionResult> FinishExamAttempt(Guid id, [FromBody] VersionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new FinishExamAttemptCommand
        {
            Id = id,
            Version = request.Version
        }, cancellationToken);

        return NoContent();
    }
}
