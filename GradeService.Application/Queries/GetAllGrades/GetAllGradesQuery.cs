using FluentResults;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetAllGrades;

public record GetAllGradesQuery : IRequest<Result<IReadOnlyList<Grade>>>;
