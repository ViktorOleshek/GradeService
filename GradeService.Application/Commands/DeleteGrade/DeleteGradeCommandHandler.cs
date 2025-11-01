using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using MediatR;
using Shared.Abstractions.Constants;

namespace GradeService.Application.Commands.DeleteGrade;

public class DeleteGradeCommandHandler
    : IRequestHandler<DeleteGradeCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;

    public DeleteGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses)
    {
        _uow = uow;
        _courses = courses;
    }

    public async Task<Result> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _uow.Grades.GetByIdAsync(request.GradeId, cancellationToken);
        if (grade is null)
            return Result.Fail("Grade not found");

        // Only Teachers need to be checked if assigned to course. Admins can delete grades from any course
        if (request.UserRole == RoleConstants.Teacher)
        {
            var allowed = await _courses.IsTeacherAssignedToCourseAsync(
                request.TeacherUserId,
                grade.CourseId,
                cancellationToken);

            if (!allowed)
                return Result.Fail("Teacher is not assigned to course");
        }

        _uow.Grades.Delete(grade);
        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
