using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.UpdateGrade;

public record UpdateGradeCommand(int UpdatedBy, int GradeId, int NewValue, string UserRole) : IRequest<Result>;


