using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.CreateExamQuestions;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.DeleteExamQuestion;
using StepByStepCoding.Application.Features.ExamQuestions.Commands.UpdateExamQuestion;
using StepByStepCoding.Application.Features.ExamQuestions.DTOs;
using StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionDetail;
using StepByStepCoding.Application.Features.ExamQuestions.Queries.GetExamQuestionsList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.ExamQuestions;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/examquestions")]
public sealed class ExamQuestionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<ExamQuestionDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? examId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExamQuestionsListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            ExamId = examId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExamQuestionDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetExamQuestionDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateExamQuestions([FromBody] CreateExamQuestionsDTO request, CancellationToken cancellationToken)
    {
        var ids = await mediator.Send(new CreateExamQuestionsCommand
        {
            ExamId = request.ExamId,
            Questions = request.Questions
        }, cancellationToken);

        return CreatedAtAction(nameof(GetList), new { examId = request.ExamId }, new { ids });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateExamQuestion(Guid id, [FromBody] UpdateExamQuestionDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateExamQuestionCommand
        {
            Id = id,
            ExamId = request.ExamId,
            Version = request.Version,
            Title = request.Title,
            Description = request.Description,
            ImagePath = request.ImagePath,
            MaxScore = request.MaxScore,
            DisplayOrder = request.DisplayOrder
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteExamQuestion(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteExamQuestionCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }
}
