using GradeService.Domain.Abstraction.Services;
using Microsoft.Extensions.Logging;
using Shared.Protos.Auth;
using static Shared.Protos.Auth.AuthService;

namespace GradeService.Infrastructure.Services.GrpcServices;

public class AuthGrpcClient : IAuthGrpcClient
{
    private readonly AuthServiceClient _client;
    private readonly ILogger<AuthGrpcClient> _logger;

    public AuthGrpcClient(
        AuthServiceClient client,
        ILogger<AuthGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Requesting user role for userId: {UserId}", userId);

            var request = new GetUserRoleRequest { UserId = userId };
            var response = await _client.GetUserRoleAsync(request, cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully retrieved user role for userId: {UserId}, role: {Role}", userId, response.Role);

            return response.Role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting user role for userId: {UserId}", userId);
            return null;
        }
    }
}
