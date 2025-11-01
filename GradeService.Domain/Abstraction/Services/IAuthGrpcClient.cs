namespace GradeService.Domain.Abstraction.Services;

public interface IAuthGrpcClient
{
    Task<string?> GetUserRoleAsync(int userId, CancellationToken cancellationToken = default);
}
