using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.DTOs.Execution;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Files.Commands.CreateLectureFile;
using StepByStepCoding.Application.Features.Files.Commands.DeleteLectureFile;
using StepByStepCoding.Application.Features.Files.Commands.RunFile;
using StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;
using StepByStepCoding.Application.Features.Files.Queries.GetLectureFilesList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Files;
using StepByStepCoding.DTOs.LectureFiles;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/lecturefiles")]
[Route("api/files")]
public sealed class LectureFilesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<LectureFileListDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        [FromQuery] Guid? lectureId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLectureFilesListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize,
            LectureId = lectureId
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FileDetailDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetFileDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [HttpPost("run")]
    [EnableRateLimiting("code-execution")]
    [RequestSizeLimit(700000)]
    public async Task<ActionResult<CodeExecutionResultDTO>> RunCode([FromBody] RunFileDTO request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new RunFileCommand
        {
            Language = request.Language,
            FileName = request.FileName,
            Code = request.Code,
            Stdin = request.Stdin
        }, cancellationToken));
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateLectureFile([FromBody] CreateLectureFileDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateLectureFileCommand
        {
            LectureId = request.LectureId,
            FileName = request.FileName,
            Language = request.Language
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateLectureFile(Guid id, [FromBody] UpdateLectureFileDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateLectureFileCommand
        {
            Id = id,
            Version = request.Version,
            FileName = request.FileName,
            Language = request.Language,
            SavedContent = request.SavedContent
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Instructor)}")]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLectureFile(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteLectureFileCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }
}
