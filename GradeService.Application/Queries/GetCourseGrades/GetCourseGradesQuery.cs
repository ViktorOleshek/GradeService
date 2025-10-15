using FluentResults;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetCourseGrades;

public record GetCourseGradesQuery(int CourseId) : IRequest<Result<IReadOnlyList<Grade>>>;


