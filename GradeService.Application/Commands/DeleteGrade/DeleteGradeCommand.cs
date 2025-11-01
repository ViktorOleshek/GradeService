using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.DeleteGrade;

public record DeleteGradeCommand(int TeacherUserId, int GradeId, string UserRole) : IRequest<Result>;


