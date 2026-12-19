using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.DTOs;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Courses.Commands.CreateCourse;
using StepByStepCoding.Application.Features.Courses.Commands.DeleteCourse;
using StepByStepCoding.Application.Features.Courses.Commands.UpdateCourse;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Features.Courses.Queries.GetCourseDetail;
using StepByStepCoding.Application.Features.Courses.Queries.GetCoursesList;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Courses;
using StepByStepCoding.Filters;

namespace StepByStepCoding.Controllers;

[ApiController]
[Authorize]
[Route("api/courses")]
public sealed class CoursesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagination<CourseDTO>>> GetList(
        [FromQuery] PageRequestDTO pagination,
        [FromQuery(Name = "RecordsPerPage")] int? recordsPerPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCoursesListQuery
        {
            Page = pagination.Page,
            PageSize = recordsPerPage ?? pagination.PageSize
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseDTO>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetCourseDetailQuery
        {
            Id = id
        }, cancellationToken));
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDTO request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(new CreateCourseCommand
        {
            Name = request.Name
        }, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] UpdateCourseDTO request, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateCourseCommand
        {
            Id = id,
            Version = request.Version,
            Name = request.Name
        }, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [ApplicationTransactional]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCourse(Guid id, [FromQuery] Guid version, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCourseCommand
        {
            Id = id,
            Version = version
        }, cancellationToken);

        return NoContent();
    }
}
