using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.UpdateGrade;

public record UpdateGradeCommand(int TeacherUserId, int GradeId, decimal NewValue) : IRequest<Result>;


