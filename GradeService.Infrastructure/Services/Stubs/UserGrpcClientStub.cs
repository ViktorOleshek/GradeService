using GradeService.Domain.Abstraction.Services;

namespace GradeService.Infrastructure.Services.Stubs;

public class UserGrpcClientStub : IUserGrpcClient
{
    public Task<IReadOnlyDictionary<int, string>> GetUserDisplayNamesAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken = default)
        => Task.FromResult((IReadOnlyDictionary<int, string>)new Dictionary<int, string>());
}


