using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace GradeService.Infrastructure.Services;

public class OutboxMessageProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxMessageProcessor> _logger;
    private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(5);
    private const int BatchSize = 10;
    private const int MaxRetryCount = 3;

    public OutboxMessageProcessor(IServiceProvider serviceProvider, ILogger<OutboxMessageProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OutboxMessageProcessor started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing outbox messages");
            }

            await Task.Delay(_processingInterval, stoppingToken);
        }

        _logger.LogInformation("OutboxMessageProcessor stopped");
    }

    private async Task ProcessOutboxMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var notificationPublisher = scope.ServiceProvider.GetRequiredService<INotificationPublisher>();

        var pendingMessages = await uow.OutboxMessages.GetPendingMessagesAsync(BatchSize, cancellationToken);

        if (!pendingMessages.Any())
        {
            return;
        }

        _logger.LogInformation("Processing {Count} outbox messages", pendingMessages.Count);

        foreach (var message in pendingMessages)
        {
            try
            {
                await ProcessMessageAsync(message, uow, notificationPublisher, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
                
                if (message.RetryCount >= MaxRetryCount)
                {
                    await uow.OutboxMessages.MarkAsFailedAsync(message.Id, ex.Message, cancellationToken);
                }
                else
                {
                    await uow.OutboxMessages.IncrementRetryCountAsync(message.Id, cancellationToken);
                }
                
                await uow.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private async Task ProcessMessageAsync(
        OutboxMessage message, 
        IUnitOfWork uow, 
        INotificationPublisher notificationPublisher, 
        CancellationToken cancellationToken)
    {
        await uow.OutboxMessages.MarkAsProcessingAsync(message.Id, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        if (message.MessageType == "GradeNotification")
        {
            var notification = JsonConvert.DeserializeObject<GradeNotification>(message.Payload);
            if (notification != null)
            {
                await notificationPublisher.PublishGradeNotificationAsync(notification);
            }
        }

        await uow.OutboxMessages.MarkAsProcessedAsync(message.Id, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully processed outbox message {MessageId}", message.Id);
    }
}
