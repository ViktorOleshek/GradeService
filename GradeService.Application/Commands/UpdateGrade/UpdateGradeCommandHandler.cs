using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using MediatR;

namespace GradeService.Application.Commands.UpdateGrade;

public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;

    public UpdateGradeCommandHandler(IUnitOfWork uow, ICourseGrpcClient courses)
    {
        _uow = uow;
        _courses = courses;
    }

    public async Task<Result> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _uow.Grades.GetByIdAsync(request.GradeId, cancellationToken);
        if (grade is null) return Result.Fail("Grade not found");

        var allowed = await _courses.IsTeacherAssignedToCourseAsync(request.TeacherUserId, grade.CourseId, cancellationToken);
        if (!allowed) return Result.Fail("Teacher is not assigned to course");

        grade.Value = request.NewValue;
        grade.UpdatedAtUtc = DateTime.UtcNow;
        _uow.Grades.Update(grade);
        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}


