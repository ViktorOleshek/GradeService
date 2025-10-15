using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using MediatR;
using Newtonsoft.Json;

namespace GradeService.Application.Commands.AddGrade;

public class AddGradeCommandHandler : IRequestHandler<AddGradeCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;

    public AddGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses,
        IUserGrpcClient users)
    {
        _uow = uow;
        _courses = courses;
        _users = users;
    }

    public async Task<Result<int>> Handle(AddGradeCommand request, CancellationToken cancellationToken)
    {
        var allowed = await _courses.IsTeacherAssignedToCourseAsync(
            request.TeacherUserId,
            request.CourseId,
            cancellationToken);
        if (!allowed)
            return Result.Fail("Teacher is not assigned to course");

        var grade = new Grade
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            Value = request.Value,
            CreatedBy = request.TeacherUserId,
        };

        var course = await _courses.GetCourseByIdAsync(request.CourseId, cancellationToken);
        var teacher = await _users.GetUserByIdAsync(request.TeacherUserId, cancellationToken);
        var student = await _users.GetUserByIdAsync(request.StudentId, cancellationToken);

        OutboxMessage? outboxMessage = null;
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

            await _uow.Grades.AddAsync(grade, cancellationToken);
            await _uow.OutboxMessages.AddAsync(outboxMessage, cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to add grade: {ex.Message}");
        }

        return Result.Ok(grade.Id);
    }
}
