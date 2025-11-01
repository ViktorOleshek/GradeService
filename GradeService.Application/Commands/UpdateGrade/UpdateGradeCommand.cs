using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.UpdateGrade;

public record UpdateGradeCommand(int TeacherUserId, int GradeId, int NewValue, string UserRole) : IRequest<Result>;


