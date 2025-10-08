namespace GradeService.Domain.Abstraction.Services;

public interface IUserGrpcClient
{
    Task<IReadOnlyDictionary<int, string>> GetUserDisplayNamesAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken = default);
}


