using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace GradeService.Infrastructure.Services;

public class OutboxMessagePublisher : IOutboxMessagePublisher
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<OutboxMessagePublisher> _logger;

    public OutboxMessagePublisher(IUnitOfWork uow, ILogger<OutboxMessagePublisher> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task PublishGradeNotificationAsync(GradeNotification notification, CancellationToken cancellationToken = default)
    {
        var outboxMessage = new OutboxMessage
        {
            MessageType = "GradeNotification",
            Payload = JsonConvert.SerializeObject(notification),
            Status = OutboxMessageStatus.Pending,
            RetryCount = 0,
            CreatedBy = 0,
        };

        await _uow.OutboxMessages.AddAsync(outboxMessage, cancellationToken);

        _logger.LogInformation("Grade notification queued for delivery: {StudentEmail}, Type: {Type}",
            notification.StudentEmail, notification.Type);
    }
}
