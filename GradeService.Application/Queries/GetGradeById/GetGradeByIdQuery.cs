using FluentResults;
using MediatR;
using GradeService.Domain.Entities;

namespace GradeService.Application.Queries.GetGradeById;

public record GetGradeByIdQuery(int Id) : IRequest<Result<Grade>>;


