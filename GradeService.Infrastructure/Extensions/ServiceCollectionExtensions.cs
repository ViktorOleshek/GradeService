using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Options;
using GradeService.Infrastructure.Options;
using GradeService.Infrastructure.Services;
using GradeService.Infrastructure.Services.Stubs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static Shared.Protos.User.UserService;

namespace GradeService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        //services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));

        // Configure gRPC services
        var grpcOptions = configuration.GetSection(GrpcServiceOptions.SectionName).Get<GrpcServiceOptions>()
            ?? new GrpcServiceOptions();

        services.Configure<GrpcServiceOptions>(configuration.GetSection(GrpcServiceOptions.SectionName));

        // Register gRPC clients
        services.AddGrpcClient<UserServiceClient>(o =>
        {
            o.Address = new Uri(grpcOptions.UserServiceUrl);
        });

        services.AddScoped<IUserGrpcClient, UserGrpcClient>();

        // Keep course client as stub for now
        services.AddSingleton<ICourseGrpcClient, CourseGrpcClientStub>();

        services.Configure<RabbitMQSettings>(configuration.GetSection("RabbitMQ"));
        services.AddScoped<INotificationPublisher, NotificationPublisher>();
        services.AddScoped<IOutboxMessagePublisher, OutboxMessagePublisher>();
        services.AddHostedService<OutboxMessageProcessor>();

        return services;
    }
}