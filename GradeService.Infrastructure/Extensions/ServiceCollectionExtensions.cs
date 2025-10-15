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

        var grpcOptions = configuration.GetSection(GrpcServiceOptions.SectionName).Get<GrpcServiceOptions>()
            ?? new GrpcServiceOptions();

        services.Configure<GrpcServiceOptions>(configuration.GetSection(GrpcServiceOptions.SectionName));

        services.AddGrpcClient<UserServiceClient>(o =>
        {
            o.Address = new Uri(grpcOptions.UserServiceUrl);
        });

        services.AddScoped<IUserGrpcClient, UserGrpcClient>();
        services.AddSingleton<ICourseGrpcClient, CourseGrpcClientStub>();

        services.Configure<RabbitMQSettings>(configuration.GetSection("RabbitMQ"));
        services.AddScoped<INotificationPublisher, NotificationPublisher>();
        services.AddHostedService<OutboxMessageProcessor>();

        AddAdditionalServices(services, configuration);

        return services;
    }

    private static IServiceCollection AddAdditionalServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
