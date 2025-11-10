using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Options;
using GradeService.Infrastructure.Options;
using GradeService.Infrastructure.Services;
using GradeService.Infrastructure.Services.GrpcServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static Shared.Protos.Auth.AuthService;
using static Shared.Protos.Course.CourseService;
using static Shared.Protos.User.UserService;

namespace GradeService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddGrpc(services, configuration);
        AddRabbitMq(services, configuration);
        AddHostedServices(services);
        AddAdditionalServices(services);

        return services;
    }

    private static void AddGrpc(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var grpcOptions = configuration
            .GetSection(GrpcServiceOptions.SectionName)
            .Get<GrpcServiceOptions>() ?? new GrpcServiceOptions();

        services.Configure<GrpcServiceOptions>(
            configuration.GetSection(GrpcServiceOptions.SectionName));

        services.AddGrpcClient<UserServiceClient>(o =>
        {
            o.Address = new Uri(grpcOptions.UserServiceUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddGrpcClient<CourseServiceClient>(o =>
        {
            o.Address = new Uri(grpcOptions.CourseServiceUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddGrpcClient<AuthServiceClient>(o =>
        {
            o.Address = new Uri(grpcOptions.AuthServiceUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddScoped<IUserGrpcClient, UserGrpcClient>();
        services.AddScoped<ICourseGrpcClient, CourseGrpcClient>();
        services.AddScoped<IAuthGrpcClient, AuthGrpcClient>();
    }

    private static void AddRabbitMq(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RabbitMQSettings>(
            configuration.GetSection(RabbitMQSettings.SectionName));

        services.AddScoped<INotificationPublisher, NotificationPublisher>();
    }

    private static void AddHostedServices(IServiceCollection services)
    {
        services.AddHostedService<OutboxMessageProcessor>();
    }

    private static void AddAdditionalServices(IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);
        services.AddScoped<INotificationService, NotificationService>();
    }
}
