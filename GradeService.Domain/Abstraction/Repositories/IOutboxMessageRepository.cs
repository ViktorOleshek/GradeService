using GradeService.Domain.Entities;

namespace GradeService.Domain.Abstraction.Repositories;

public interface IOutboxMessageRepository : IRepository<OutboxMessage>
{
    Task<IReadOnlyList<OutboxMessage>> GetPendingMessagesAsync(int batchSize, CancellationToken cancellationToken = default);
    Task MarkAsProcessingAsync(int messageId, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(int messageId, CancellationToken cancellationToken = default);
    Task MarkAsFailedAsync(int messageId, string errorMessage, CancellationToken cancellationToken = default);
    Task IncrementRetryCountAsync(int messageId, CancellationToken cancellationToken = default);
}
