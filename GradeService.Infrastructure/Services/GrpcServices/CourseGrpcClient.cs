using GradeService.Domain.Abstraction.Services;
using GradeService.Domain.Models;
using Microsoft.Extensions.Logging;
using Shared.Protos.Course;
using static Shared.Protos.Course.CourseService;

namespace GradeService.Infrastructure.Services.GrpcServices;

internal class CourseGrpcClient : ICourseGrpcClient
{
    private readonly CourseServiceClient _client;
    private readonly ILogger<CourseGrpcClient> _logger;

    public CourseGrpcClient(
        CourseServiceClient client,
        ILogger<CourseGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> IsTeacherAssignedToCourseAsync(
        int teacherUserId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Checking if teacher {TeacherId} is assigned to course {CourseId}",
                teacherUserId,
                courseId);

            var request = new IsTeacherAssignedToCourseRequest
            {
                TeacherId = teacherUserId,
                CourseId = courseId,
            };

            var response = await _client.IsTeacherAssignedToCourseAsync(
                request,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Teacher {TeacherId} assignment to course {CourseId}: {IsAssigned}",
                teacherUserId,
                courseId,
                response.IsAssigned);

            return response.IsAssigned;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in IsTeacherAssignedToCourseAsync for teacher {TeacherId} and course {CourseId}",
                teacherUserId, courseId);
            return false;
        }
    }

    public async Task<IReadOnlyList<int>> GetStudentIdsByCourseAsync(
        int courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Requesting student IDs for course {CourseId}",
                courseId);

            var request = new GetStudentIdsByCourseRequest
            {
                CourseId = courseId,
            };

            var response = await _client.GetStudentIdsByCourseAsync(
                request,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Retrieved {Count} student IDs for course {CourseId}",
                response.StudentIds.Count,
                courseId);

            return response.StudentIds;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in GetStudentIdsByCourseAsync for course {CourseId}",
                courseId);
            return Array.Empty<int>();
        }
    }

    public async Task<CourseInfo?> GetCourseByIdAsync(
        int courseId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Requesting course info for courseId: {CourseId}",
                courseId);

            var request = new GetCourseByIdRequest
            {
                CourseId = courseId,
            };

            var response = await _client.GetCourseByIdAsync(
                request,
                cancellationToken: cancellationToken);

            var courseInfo = new CourseInfo
            {
                Id = response.Id,
                Name = response.Name,
            };

            _logger.LogInformation(
                "Successfully retrieved course info for courseId: {CourseId}",
                courseId);

            return courseInfo;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in GetCourseByIdAsync for courseId: {CourseId}",
                courseId);
            return null;
        }
    }

}
