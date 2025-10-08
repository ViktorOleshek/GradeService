using FluentResults;
using MediatR;
using GradeService.Domain.Entities;

namespace GradeService.Application.Queries.GetCourseGrades;

public record GetCourseGradesQuery(int CourseId) : IRequest<Result<IReadOnlyList<Grade>>>;


