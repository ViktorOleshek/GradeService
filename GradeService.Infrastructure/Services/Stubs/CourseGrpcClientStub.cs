using GradeService.Domain.Abstraction.Services;

namespace GradeService.Infrastructure.Services.Stubs;

public class CourseGrpcClientStub : ICourseGrpcClient
{
    public Task<IReadOnlyList<int>> GetStudentIdsByCourseAsync(int courseId, CancellationToken cancellationToken = default)
        => Task.FromResult((IReadOnlyList<int>)Array.Empty<int>());

    public Task<bool> IsTeacherAssignedToCourseAsync(int teacherUserId, int courseId, CancellationToken cancellationToken = default)
        => Task.FromResult(true);
}


