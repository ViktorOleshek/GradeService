using FluentResults;
using MediatR;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;

namespace GradeService.Application.Queries.GetCourseGrades;

public class GetCourseGradesQueryHandler : IRequestHandler<GetCourseGradesQuery, Result<IReadOnlyList<Grade>>>
{
    private readonly IGradeRepository _grades;

    public GetCourseGradesQueryHandler(IGradeRepository grades)
    {
        _grades = grades;
    }

    public async Task<Result<IReadOnlyList<Grade>>> Handle(GetCourseGradesQuery request, CancellationToken cancellationToken)
    {
        var list = await _grades.GetByCourseIdAsync(request.CourseId, cancellationToken);
        return Result.Ok(list);
    }
}


