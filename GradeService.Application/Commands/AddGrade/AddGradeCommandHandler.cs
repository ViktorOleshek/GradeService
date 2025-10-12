using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Commands.AddGrade;

public class AddGradeCommandHandler : IRequestHandler<AddGradeCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;

    public AddGradeCommandHandler(IUnitOfWork uow, ICourseGrpcClient courses)
    {
        _uow = uow;
        _courses = courses;
    }

    public async Task<Result<int>> Handle(AddGradeCommand request, CancellationToken cancellationToken)
    {
        var allowed = await _courses.IsTeacherAssignedToCourseAsync(request.TeacherUserId, request.CourseId, cancellationToken);
        if (!allowed) return Result.Fail("Teacher is not assigned to course");

        var grade = new Grade
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            Value = request.Value,
            CreatedAtUtc = DateTime.UtcNow,
        };

        await _uow.Grades.AddAsync(grade, cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Ok(grade.Id);
    }
}


