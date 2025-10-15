using GradeService.Domain.Entities;
using GradeService.Domain.Models;

namespace GradeService.Domain.Abstraction.Services;

public interface INotificationService
{
    Task<OutboxMessage?> CreateGradeNotificationAsync(
        int studentId,
        int teacherId,
        int courseId,
        int gradeValue,
        int? previousGradeValue,
        NotificationType notificationType,
        CancellationToken cancellationToken = default);
}
