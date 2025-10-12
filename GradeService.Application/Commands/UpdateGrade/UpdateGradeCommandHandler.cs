using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;
using MediatR;
using INotificationPublisher = GradeService.Domain.Abstraction.Services.INotificationPublisher;

namespace GradeService.Application.Commands.UpdateGrade;

public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;
    private readonly INotificationPublisher _notificationPublisher;

    public UpdateGradeCommandHandler(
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

    public async Task<Result> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _uow.Grades.GetByIdAsync(request.GradeId, cancellationToken);
        if (grade is null) return Result.Fail("Grade not found");

        var allowed = await _courses.IsTeacherAssignedToCourseAsync(request.TeacherUserId, grade.CourseId, cancellationToken);
        if (!allowed) return Result.Fail("Teacher is not assigned to course");

        var oldValue = grade.Value;
        grade.Value = request.NewValue;
        grade.UpdatedAtUtc = DateTime.UtcNow;
        grade.UpdatedBy = request.TeacherUserId;
        _uow.Grades.Update(grade);
        await _uow.SaveChangesAsync(cancellationToken);

        // Send notification about grade update
        try
        {
            var course = await _courses.GetCourseByIdAsync(grade.CourseId, cancellationToken);
            var teacher = await _users.GetUserByIdAsync(request.TeacherUserId, cancellationToken);
            var student = await _users.GetUserByIdAsync(grade.StudentId, cancellationToken);

            if (course != null && teacher != null && student != null)
            {
                var notification = new GradeNotification
                {
                    StudentEmail = student.Email,
                    TeacherName = $"{teacher.FirstName} {teacher.LastName}",
                    SubjectName = course.Name,
                    GradeValue = request.NewValue.ToString(),
                    PreviousGradeValue = oldValue.ToString(),
                    Date = grade.UpdatedAtUtc ?? DateTime.UtcNow,
                    Type = NotificationType.GradeUpdated
                };

                await _notificationPublisher.PublishGradeNotificationAsync(notification);
            }
        }
        catch (Exception ex)
        {
            // Log error but don't fail the operation
            // TODO: Add proper logging
        }

        return Result.Ok();
    }
}


