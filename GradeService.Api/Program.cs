using GradeService.Api.Extensions;
using GradeService.Api.Middleware;
using GradeService.Application.Extensions;
using GradeService.Infrastructure.Extensions;
using GradeService.Persistence.Extensions;
using GradeService.Persistence.Data;
using Shared.Protos.Auth;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// Add services to the container.

services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
services.AddOpenApi();

// Add health checks
services.AddHealthChecks();

// Add gRPC client for AuthService
services.AddGrpcClient<AuthService.AuthServiceClient>(options =>
{
    options.Address = new Uri(configuration["GrpcServices:AuthServiceUrl"] ?? "https://auth:7001");
    options.ChannelOptionsActions.Add(channelOptions =>
    {
        channelOptions.HttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
    });
});

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

var app = builder.Build();

// Apply database migrations
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GradeDbContext>();
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GradeService API v1");
        c.RoutePrefix = string.Empty;
    });
}

// Only use HTTPS redirection in development
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map health check endpoint
app.MapHealthChecks("/health");

app.Run();
