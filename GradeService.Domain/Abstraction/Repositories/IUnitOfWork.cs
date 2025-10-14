namespace GradeService.Domain.Abstraction.Repositories;

public interface IUnitOfWork
{
    IGradeRepository Grades { get; }
    IOutboxMessageRepository OutboxMessages { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}


