using AutoMapper;
using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using MediatR;
using Shared.Abstractions.Constants;

namespace GradeService.Application.Commands.AddGrade;

public class AddGradeCommandHandler : IRequestHandler<AddGradeCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICourseGrpcClient _courses;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public AddGradeCommandHandler(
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

    public async Task<Result<int>> Handle(AddGradeCommand request, CancellationToken cancellationToken)
    {
        // Only Teachers need to be checked if assigned to course. Admins can add grades to any course
        if (request.UserRole == RoleConstants.Teacher)
        {
            var allowed = await _courses.IsTeacherAssignedToCourseAsync(
                request.TeacherUserId,
                request.CourseId,
                cancellationToken);

            if (!allowed)
                return Result.Fail("Teacher is not assigned to course");
        }

        var grade = _mapper.Map<Grade>(request);

        var outboxMessage = await _notificationService.CreateGradeNotificationAsync(
            request.StudentId,
            request.TeacherUserId,
            request.CourseId,
            request.Value,
            null,
            NotificationType.GradeAdded,
            cancellationToken);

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
