using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Shared.Protos.User;
using static Shared.Protos.User.UserService;

namespace GradeService.Infrastructure.Services.GrpcServices;

public class UserGrpcClient : IUserGrpcClient
{
    private readonly UserServiceClient _client;
    private readonly ILogger<UserGrpcClient> _logger;

    public UserGrpcClient(
        UserServiceClient client,
        ILogger<UserGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<IReadOnlyDictionary<int, string>> GetUserDisplayNamesAsync(
        IReadOnlyCollection<int> userIds,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Requesting display names for {Count} users", userIds.Count);

            var request = new GetUserDisplayNamesRequest();
            request.UserIds.AddRange(userIds);

            var response = await _client.GetUserDisplayNamesAsync(request, cancellationToken: cancellationToken);

            var result = response.UserDisplayNames
                .ToDictionary(x => x.UserId, x => x.DisplayName);

            _logger.LogInformation("Successfully retrieved {Count} display names", result.Count);

            return result;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while getting user display names");
            return new Dictionary<int, string>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while getting user display names");
            return new Dictionary<int, string>();
        }
    }

    public async Task<UserInfo?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Requesting user data for userId: {UserId}", userId);

            var request = new GetUserByIdRequest { UserId = userId };
            var response = await _client.GetUserByIdAsync(request, cancellationToken: cancellationToken);

            var userInfo = new UserInfo
            {
                Id = response.Id,
                FirstName = ExtractFirstName(response.FullName),
                LastName = ExtractLastName(response.FullName),
                Email = response.Email,
            };

            _logger.LogInformation("Successfully retrieved user data for userId: {UserId}", userId);

            return userInfo;
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            _logger.LogWarning("User not found: {UserId}", userId);
            return null;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while getting user by id: {UserId}", userId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while getting user by id: {UserId}", userId);
            return null;
        }
    }

    private static string ExtractFirstName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts [0] : string.Empty;
    }

    private static string ExtractLastName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;
    }
}
