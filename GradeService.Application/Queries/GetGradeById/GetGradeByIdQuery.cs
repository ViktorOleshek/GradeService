using FluentResults;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetGradeById;

public record GetGradeByIdQuery(int Id) : IRequest<Result<Grade>>;


