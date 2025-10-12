using Microsoft.OpenApi.Models;

namespace GradeService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "GradeService API",
                Version = "v1",
                Description = "API for managing student grades",
                Contact = new OpenApiContact
                {
                    Name = "GradeService Team",
                    Email = "support@gradeservice.com"
                }
            });
        });

        return services;
    }
}
