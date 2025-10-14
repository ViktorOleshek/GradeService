using GradeService.Domain.Abstraction.Repositories;
using GradeService.Persistence.Data;

namespace GradeService.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly GradeDbContext _dbContext;
    public IGradeRepository Grades { get; }
    public IOutboxMessageRepository OutboxMessages { get; }

    public UnitOfWork(GradeDbContext dbContext, IGradeRepository grades, IOutboxMessageRepository outboxMessages)
    {
        _dbContext = dbContext;
        Grades = grades;
        OutboxMessages = outboxMessages;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}


