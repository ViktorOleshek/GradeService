using GradeService.Domain.Abstraction.Repositories;
using GradeService.Persistence.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace GradeService.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly GradeDbContext _dbContext;
    private IDbContextTransaction? _currentTransaction;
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

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
            return;

        _currentTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _currentTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}


