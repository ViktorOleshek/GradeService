namespace GradeService.Domain.Abstraction.Repositories;

public interface IUnitOfWork
{
    IGradeRepository Grades { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}


