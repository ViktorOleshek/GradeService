using GradeService.Application.Commands.AddGrade;
using GradeService.Application.Commands.DeleteGrade;
using GradeService.Application.Commands.UpdateGrade;
using GradeService.Application.Queries.GetCourseGrades;
using GradeService.Application.Queries.GetGradeById;
using GradeService.Application.Queries.GetStudentGrades;
using GradeService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GradeService.Api.Controllers;

[ApiController]
[Route("api/grades")]
public class GradesController : ControllerBase
{
    private readonly IMediator _mediator;
    public GradesController(IMediator mediator) => _mediator = mediator;

    public record AddGradeRequest(
        [Required] int TeacherUserId,
        [Required] int StudentId,
        [Required] int CourseId,
        [Range(1, 100)] int Value);

    public record UpdateGradeRequest(
        [Required] int TeacherUserId,
        [Range(1, 100)] int NewValue);

    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<int>> Add([FromBody] AddGradeRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddGradeCommand(req.TeacherUserId, req.StudentId, req.CourseId, req.Value), ct);
        if (result.IsFailed) return Forbid(result.Errors.First().Message);
        return Ok(result.Value);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> Update([FromRoute] int id, [FromBody] UpdateGradeRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateGradeCommand(req.TeacherUserId, id, req.NewValue), ct);
        if (result.IsFailed) return Forbid(result.Errors.First().Message);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> Delete([FromRoute] int id, [FromQuery] int teacherUserId, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteGradeCommand(teacherUserId, id), ct);
        if (result.IsFailed) return Forbid(result.Errors.First().Message);
        return NoContent();
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Grade), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Grade>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetGradeByIdQuery(id), ct);
        if (result.IsFailed) return NotFound(result.Errors.First().Message);
        return Ok(result.Value);
    }

    [HttpGet("student/{studentId}")]
    [ProducesResponseType(typeof(IReadOnlyList<Grade>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Grade>>> GetStudentGrades([FromRoute] int studentId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetStudentGradesQuery(studentId), ct);
        return Ok(result.ValueOrDefault);
    }

    [HttpGet("course/{courseId}")]
    [ProducesResponseType(typeof(IReadOnlyList<Grade>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Grade>>> GetCourseGrades([FromRoute] int courseId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCourseGradesQuery(courseId), ct);
        return Ok(result.ValueOrDefault);
    }
}


