using FluentResults;
using MediatR;
using GradeService.Domain.Entities;

namespace GradeService.Application.Queries.GetStudentGrades;

public record GetStudentGradesQuery(int StudentId) : IRequest<Result<IReadOnlyList<Grade>>>;


