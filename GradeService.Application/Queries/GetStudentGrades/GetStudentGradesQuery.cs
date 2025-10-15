using FluentResults;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetStudentGrades;

public record GetStudentGradesQuery(int StudentId) : IRequest<Result<IReadOnlyList<Grade>>>;


