using GradeService.Domain.Models;

namespace GradeService.Domain.Abstraction.Services;

public interface ICourseGrpcClient
{
    Task<bool> IsTeacherAssignedToCourseAsync(
        int teacherUserId,
        int courseId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<int>> GetStudentIdsByCourseAsync(
        int courseId,
        CancellationToken cancellationToken = default);

    Task<CourseInfo?> GetCourseByIdAsync(
        int courseId,
        CancellationToken cancellationToken = default);
}
