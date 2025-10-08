using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using GradeService.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace GradeService.Persistence.Repositories;

public class GradeRepository : BaseRepository<Grade>, IGradeRepository
{
    public GradeRepository(GradeDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Grade>> GetByCourseAndStudentsAsync(int courseId, IReadOnlyCollection<int> studentIds, CancellationToken cancellationToken = default)
    {
        return await DbContext.Grades
            .Where(g => g.CourseId == courseId && studentIds.Contains(g.StudentId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Grade>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Grades.Where(g => g.CourseId == courseId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Grade>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Grades.Where(g => g.StudentId == studentId).ToListAsync(cancellationToken);
    }
}


