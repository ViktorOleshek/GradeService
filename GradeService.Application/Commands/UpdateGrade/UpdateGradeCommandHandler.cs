using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using MediatR;
using Newtonsoft.Json;

namespace GradeService.Application.Commands.UpdateGrade;

public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;

    public UpdateGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses,
        IUserGrpcClient users)
    {
        _uow = uow;
        _courses = courses;
        _users = users;
    }

    public async Task<Result> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _uow.Grades.GetByIdAsync(request.GradeId, cancellationToken);
        if (grade is null)
            return Result.Fail("Grade not found");

        var allowed = await _courses.IsTeacherAssignedToCourseAsync(request.TeacherUserId, grade.CourseId, cancellationToken);
        if (!allowed)
            return Result.Fail("Teacher is not assigned to course");

        var oldValue = grade.Value;
        grade.Value = request.NewValue;
        grade.UpdatedAtUtc = DateTime.UtcNow;
        grade.UpdatedBy = request.TeacherUserId;

        var course = await _courses.GetCourseByIdAsync(grade.CourseId, cancellationToken);
        var teacher = await _users.GetUserByIdAsync(request.TeacherUserId, cancellationToken);
        var student = await _users.GetUserByIdAsync(grade.StudentId, cancellationToken);

        OutboxMessage? outboxMessage = null;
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
                Type = NotificationType.GradeUpdated,
            };

            outboxMessage = new OutboxMessage
            {
                MessageType = "GradeNotification",
                Payload = JsonConvert.SerializeObject(notification),
                Status = OutboxMessageStatus.Pending,
                RetryCount = 0,
                CreatedBy = 0,
            };
        }

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            _uow.Grades.Update(grade);
            await _uow.OutboxMessages.AddAsync(outboxMessage, cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to add grade: {ex.Message}");
        }

        return Result.Ok();
    }
}
