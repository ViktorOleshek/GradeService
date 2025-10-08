using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.AddGrade;

public record AddGradeCommand(int TeacherUserId, int StudentId, int CourseId, decimal Value) : IRequest<Result<int>>;


