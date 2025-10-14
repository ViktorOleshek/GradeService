using GradeService.Domain.Models;

namespace GradeService.Domain.Abstraction.Services;

public interface IOutboxMessagePublisher
{
    Task PublishGradeNotificationAsync(GradeNotification notification, CancellationToken cancellationToken = default);
}
