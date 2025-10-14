using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using GradeService.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace GradeService.Persistence.Repositories;

public class OutboxMessageRepository : BaseRepository<OutboxMessage>, IOutboxMessageRepository
{
    public OutboxMessageRepository(GradeDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingMessagesAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(x => x.Status == OutboxMessageStatus.Pending)
            .OrderBy(x => x.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsProcessingAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var message = await DbSet.FindAsync([messageId], cancellationToken);
        if (message != null)
        {
            message.Status = OutboxMessageStatus.Processing;
            message.ProcessedAtUtc = DateTime.UtcNow;
            DbSet.Update(message);
        }
    }

    public async Task MarkAsProcessedAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var message = await DbSet.FindAsync([messageId], cancellationToken);
        if (message != null)
        {
            message.Status = OutboxMessageStatus.Processed;
            message.ProcessedAtUtc = DateTime.UtcNow;
            DbSet.Update(message);
        }
    }

    public async Task MarkAsFailedAsync(int messageId, string errorMessage, CancellationToken cancellationToken = default)
    {
        var message = await DbSet.FindAsync([messageId], cancellationToken);
        if (message != null)
        {
            message.Status = OutboxMessageStatus.Failed;
            message.ErrorMessage = errorMessage;
            message.ProcessedAtUtc = DateTime.UtcNow;
            DbSet.Update(message);
        }
    }

    public async Task IncrementRetryCountAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var message = await DbSet.FindAsync([messageId], cancellationToken);
        if (message != null)
        {
            message.RetryCount++;
            message.Status = OutboxMessageStatus.Pending; // Reset to pending for retry
            DbSet.Update(message);
        }
    }
}
