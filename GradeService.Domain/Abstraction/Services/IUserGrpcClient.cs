using GradeService.Domain.Models;

namespace GradeService.Domain.Abstraction.Services;

public interface IUserGrpcClient
{
    Task<IReadOnlyDictionary<int, string>> GetUserDisplayNamesAsync(
        IReadOnlyCollection<int> userIds,
        CancellationToken cancellationToken = default);

    Task<UserInfo?> GetUserByIdAsync(
        int userId,
        CancellationToken cancellationToken = default);
}
