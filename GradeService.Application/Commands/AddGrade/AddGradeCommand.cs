using FluentResults;
using MediatR;

namespace GradeService.Application.Commands.AddGrade;

public record AddGradeCommand(int CreatedBy, int StudentId, int CourseId, int Value, string UserRole) : IRequest<Result<int>>;


