using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GradeService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        //services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        //_ = services.BuildServiceProvider().GetRequiredService<IOptions<DatabaseOptions>>();
        //services.AddSingleton<ICourseGrpcClient, Stubs.CourseGrpcClientStub>();
        //services.AddSingleton<IUserGrpcClient, Stubs.UserGrpcClientStub>();
        return services;
    }
}