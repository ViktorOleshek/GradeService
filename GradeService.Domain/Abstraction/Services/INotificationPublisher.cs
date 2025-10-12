using GradeService.Domain.Models;

namespace GradeService.Domain.Abstraction.Services;

public interface INotificationPublisher
{
    Task PublishGradeNotificationAsync(GradeNotification notification);
}
