using GradeService.Api.Extensions;
using GradeService.Api.Middleware;
using GradeService.Application.Extensions;
using GradeService.Infrastructure.Extensions;
using GradeService.Persistence.Extensions;
using Shared.Protos.Auth;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// Add services to the container.

services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
services.AddOpenApi();

// Add gRPC client for AuthService
services.AddGrpcClient<AuthService.AuthServiceClient>(options =>
{
    options.Address = new Uri("https://localhost:7001"); // AuthService HTTPS port
});

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

var app = builder.Build();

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

app.UseHttpsRedirection();

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
