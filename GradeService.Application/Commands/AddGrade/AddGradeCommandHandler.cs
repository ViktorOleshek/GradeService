using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using MediatR;
using INotificationPublisher = GradeService.Domain.Abstraction.Services.INotificationPublisher;

namespace GradeService.Application.Commands.AddGrade;

public class AddGradeCommandHandler : IRequestHandler<AddGradeCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;
    private readonly INotificationPublisher _notificationPublisher;

    public AddGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses,
        IUserGrpcClient users,
        INotificationPublisher notificationPublisher)
    {
        _uow = uow;
        _courses = courses;
        _users = users;
        _notificationPublisher = notificationPublisher;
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
            CreatedBy = request.TeacherUserId,
        };

        await _uow.Grades.AddAsync(grade, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // Send notification about new grade
        try
        {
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
                    Type = NotificationType.GradeAdded
                };

                await _notificationPublisher.PublishGradeNotificationAsync(notification);
            }
        }
        catch (Exception ex)
        {
            // Log error but don't fail the operation
            // TODO: Add proper logging
        }

        return Result.Ok(grade.Id);
    }
}


