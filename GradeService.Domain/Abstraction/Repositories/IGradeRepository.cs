using GradeService.Domain.Entities;

namespace GradeService.Domain.Abstraction.Repositories;

public interface IGradeRepository : IRepository<Grade>
{
    Task<IReadOnlyList<Grade>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Grade>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Grade>> GetByCourseAndStudentsAsync(int courseId, IReadOnlyCollection<int> studentIds, CancellationToken cancellationToken = default);
}


