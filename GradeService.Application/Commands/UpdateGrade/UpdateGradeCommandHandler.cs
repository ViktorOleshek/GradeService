using AutoMapper;
using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;
using MediatR;
using Shared.Abstractions.Constants;

namespace GradeService.Application.Commands.UpdateGrade;

public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public UpdateGradeCommandHandler(
        IUnitOfWork uow,
        ICourseGrpcClient courses,
        IMapper mapper,
        INotificationService notificationService)
    {
        _uow = uow;
        _courses = courses;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<Result> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _uow.Grades.GetByIdAsync(request.GradeId, cancellationToken);
        if (grade is null)
            return Result.Fail("Grade not found");

        // Only Teachers need to be checked if assigned to course. Admins can update grades for any course
        if (request.UserRole == RoleConstants.Teacher)
        {
            var allowed = await _courses.IsTeacherAssignedToCourseAsync(
                request.TeacherUserId,
                grade.CourseId,
                cancellationToken);

            if (!allowed)
                return Result.Fail("Teacher is not assigned to course");
        }

        var oldValue = grade.Value;
        _mapper.Map(request, grade);

        var outboxMessage = await _notificationService.CreateGradeNotificationAsync(
            grade.StudentId,
            request.TeacherUserId,
            grade.CourseId,
            request.NewValue,
            oldValue,
            NotificationType.GradeUpdated,
            cancellationToken);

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
            return Result.Fail($"Failed to update grade: {ex.Message}");
        }

        return Result.Ok();
    }
}
