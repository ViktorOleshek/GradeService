using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using MediatR;

namespace GradeService.Application.Commands.AddGrade;

public class AddGradeCommandHandler : IRequestHandler<AddGradeCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;
    private readonly IOutboxMessagePublisher _outboxMessagePublisher;

    public AddGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses,
        IUserGrpcClient users,
        IOutboxMessagePublisher outboxMessagePublisher)
    {
        _uow = uow;
        _courses = courses;
        _users = users;
        _outboxMessagePublisher = outboxMessagePublisher;
    }

    public async Task<Result<int>> Handle(AddGradeCommand request, CancellationToken cancellationToken)
    {
        var allowed = await _courses.IsTeacherAssignedToCourseAsync(request.TeacherUserId, request.CourseId, cancellationToken);
        if (!allowed)
            return Result.Fail("Teacher is not assigned to course");

        var grade = new Grade
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            Value = request.Value,
            CreatedBy = request.TeacherUserId,
        };

        await _uow.Grades.AddAsync(grade, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        var course = await _courses.GetCourseByIdAsync(request.CourseId, cancellationToken);
        var teacher = await _users.GetUserByIdAsync(request.TeacherUserId, cancellationToken);
        var student = await _users.GetUserByIdAsync(request.StudentId, cancellationToken);

        if (course != null && teacher != null && student != null)
        {
            var notification = new GradeNotification
            {
                StudentEmail = student.Email,
                TeacherName = $"{teacher.FirstName} {teacher.LastName}",
                SubjectName = course.Name,
                GradeValue = request.Value.ToString(),
                Date = grade.CreatedAtUtc,
                Type = NotificationType.GradeAdded,
            };

            await _outboxMessagePublisher.PublishGradeNotificationAsync(notification, cancellationToken);
        }

        await _uow.SaveChangesAsync(cancellationToken);
        return Result.Ok(grade.Id);
    }
}
