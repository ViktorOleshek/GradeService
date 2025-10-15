using FluentResults;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetAllGradesForReporting;

public record GetAllGradesForReportingQuery(DateTime? FromUtc, DateTime? ToUtc) : IRequest<Result<IReadOnlyList<Grade>>>;


