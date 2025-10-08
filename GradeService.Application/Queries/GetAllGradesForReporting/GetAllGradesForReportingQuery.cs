using FluentResults;
using MediatR;
using GradeService.Domain.Entities;

namespace GradeService.Application.Queries.GetAllGradesForReporting;

public record GetAllGradesForReportingQuery(DateTime? FromUtc, DateTime? ToUtc) : IRequest<Result<IReadOnlyList<Grade>>>;


