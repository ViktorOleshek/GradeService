using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;

namespace GradeService.Infrastructure.Services.Stubs;

public class UserGrpcClientStub : IUserGrpcClient
{
    public Task<IReadOnlyDictionary<int, string>> GetUserDisplayNamesAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken = default)
        => Task.FromResult((IReadOnlyDictionary<int, string>)new Dictionary<int, string>());

    public Task<UserInfo?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
        => Task.FromResult<UserInfo?>(new UserInfo 
        { 
            Id = userId, 
            FirstName = "User", 
            LastName = $"{userId}", 
            Email = $"user{userId}@example.com" 
        });
}


