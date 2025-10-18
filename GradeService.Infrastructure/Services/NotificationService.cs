using AutoMapper;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;

namespace GradeService.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly ICourseGrpcClient _courses;
    private readonly IUserGrpcClient _users;
    private readonly IMapper _mapper;

    public NotificationService(
        ICourseGrpcClient courses,
        IUserGrpcClient users,
        IMapper mapper)
    {
        _courses = courses;
        _users = users;
        _mapper = mapper;
    }

    public async Task<OutboxMessage?> CreateGradeNotificationAsync(
        int studentId,
        int teacherId,
        int courseId,
        int gradeValue,
        int? previousGradeValue,
        NotificationType notificationType,
        CancellationToken cancellationToken = default)
    {
        var course = await _courses.GetCourseByIdAsync(courseId, cancellationToken);
        var teacher = await _users.GetUserByIdAsync(teacherId, cancellationToken);
        var student = await _users.GetUserByIdAsync(studentId, cancellationToken);

        if (course == null || teacher == null || student == null)
            return null;

        var notification = new GradeNotification
        {
            StudentEmail = student.Email,
            TeacherName = $"{teacher.FirstName} {teacher.LastName}",
            SubjectName = course.Name,
            GradeValue = gradeValue.ToString(),
            PreviousGradeValue = previousGradeValue?.ToString(),
            Date = DateTime.UtcNow,
            Type = notificationType,
        };

        return _mapper.Map<OutboxMessage>(notification);
    }
}
