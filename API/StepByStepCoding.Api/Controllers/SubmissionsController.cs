using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Submissions.Commands.GradeSubmission;
using StepByStepCoding.Application.Features.Submissions.Commands.SubmitCode;
using StepByStepCoding.Application.Features.Submissions.DTOs;
using StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionByAttemptAndQuestion;
using StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionDetail;
using StepByStepCoding.Application.Features.Submissions.Queries.GetSubmissionsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Submissions;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/submissions")]
public sealed class SubmissionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<SubmissionListDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? questionId,
        [FromQuery] Guid? attemptId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSubmissionsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            QuestionId = questionId,
            AttemptId = attemptId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SubmissionDetailDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetSubmissionDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [HttpGet("attempt/{attemptId:guid}/question/{questionId:guid}")]
    public async Task<ActionResult<SubmissionDetailDTO>> GetByAttemptAndQuestion(
        Guid attemptId,
        Guid questionId,
        CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetSubmissionByAttemptAndQuestionQuery
        {
            AttemptId = attemptId,
            QuestionId = questionId
        }, cancellationToken));
    }

    [Authorize(Roles = nameof(UserRole.Student))]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> SubmitCode([FromBody] SubmitCodeDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new SubmitCodeCommand
        {
            AttemptId = request.AttemptId,
            QuestionId = request.QuestionId,
            SubmittedCode = request.SubmittedCode,
            Language = request.Language
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost("{id:guid}/grade")]
    public async Task<IActionResult> GradeSubmission(Guid id, [FromBody] GradeSubmissionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new GradeSubmissionCommand
        {
            Id = id,
            Version = request.Version,
            Score = request.Score,
            Feedback = request.Feedback
        }, cancellationToken);

        return NoContent();
    }
}
