using GradeService.Application.Commands.AddGrade;
using GradeService.Application.Commands.DeleteGrade;
using GradeService.Application.Commands.UpdateGrade;
using GradeService.Application.Queries.GetAllGrades;
using GradeService.Application.Queries.GetCourseGrades;
using GradeService.Application.Queries.GetGradeById;
using GradeService.Application.Queries.GetStudentGrades;
using GradeService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace GradeService.Api.Controllers;

[ApiController]
[Route("api/grades")]
public class GradesController : ControllerBase
{
    private readonly IMediator _mediator;
    public GradesController(IMediator mediator) => _mediator = mediator;

    public record AddGradeRequest(
        [Required] int StudentId,
        [Required] int CourseId,
        [Range(1, 100)] int Value);

    public record UpdateGradeRequest(
        [Range(1, 100)] int NewValue);

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<Grade>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Grade>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllGradesQuery(), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<int>> Add([FromBody] AddGradeRequest req, CancellationToken ct)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "";
        
        if (!int.TryParse(userId, out var createdBy))
            return Unauthorized("Invalid user ID in token");
        
        var result = await _mediator.Send(new AddGradeCommand(createdBy, req.StudentId, req.CourseId, req.Value, userRole), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Update([FromRoute] int id, [FromBody] UpdateGradeRequest req, CancellationToken ct)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "";
        
        if (!int.TryParse(userId, out var updatedBy))
            return Unauthorized("Invalid user ID in token");
        
        var result = await _mediator.Send(new UpdateGradeCommand(updatedBy, id, req.NewValue, userRole), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "";
        
        if (!int.TryParse(userId, out var deletedBy))
            return Unauthorized("Invalid user ID in token");
        
        var result = await _mediator.Send(new DeleteGradeCommand(deletedBy, id, userRole), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Grade>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetGradeByIdQuery(id), ct);
        if (result.IsFailed)
            return NotFound(result.Errors.First().Message);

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
