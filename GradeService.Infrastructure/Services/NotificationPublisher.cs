using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;
using GradeService.Domain.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace GradeService.Infrastructure.Services;

public class NotificationPublisher : INotificationPublisher, IDisposable
{
    private IConnection _connection = null!;
    private IChannel _channel = null!;
    private readonly ILogger<NotificationPublisher> _logger;
    private readonly RabbitMQSettings _settings;
    private readonly SemaphoreSlim _initializationSemaphore = new(1, 1);
    private bool _initialized = false;

    public NotificationPublisher(
        ILogger<NotificationPublisher> logger,
        IOptions<RabbitMQSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    private async Task InitializeAsync()
    {
        if (_initialized) return;

        await _initializationSemaphore.WaitAsync();
        try
        {
            if (_initialized) return;

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            // Declare exchange
            await _channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Direct,
                durable: true);

            _initialized = true;
            _logger.LogInformation("NotificationPublisher initialized");
        }
        finally
        {
            _initializationSemaphore.Release();
        }
    }

    public async Task PublishGradeNotificationAsync(GradeNotification notification)
    {
        await InitializeAsync();

        try
        {
            var message = JsonConvert.SerializeObject(notification);
            var body = Encoding.UTF8.GetBytes(message);

            var properties = new BasicProperties
            {
                Persistent = true
            };

            await _channel.BasicPublishAsync(
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                mandatory: false,
                basicProperties: properties,
                body: body
            );

            _logger.LogInformation("Published grade notification for student: {StudentEmail}, Type: {Type}",
                notification.StudentEmail, notification.Type);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish grade notification for student: {StudentEmail}",
                notification.StudentEmail);
            throw;
        }
    }

    public void Dispose()
    {
        try
        {
            _channel?.CloseAsync();
            _connection?.CloseAsync();
        }
        catch
        {
            // Ignore exceptions during disposal
        }
        finally
        {
            _channel?.Dispose();
            _connection?.Dispose();
            _initializationSemaphore?.Dispose();
        }
    }
}
