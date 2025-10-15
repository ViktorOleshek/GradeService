using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetAllGradesForReporting;

public class GetAllGradesForReportingQueryHandler
    : IRequestHandler<GetAllGradesForReportingQuery, Result<IReadOnlyList<Grade>>>
{
    private readonly IGradeRepository _grades;

    public GetAllGradesForReportingQueryHandler(IGradeRepository grades)
    {
        _grades = grades;
    }

    public async Task<Result<IReadOnlyList<Grade>>> Handle(GetAllGradesForReportingQuery request, CancellationToken cancellationToken)
    {
        // This can be optimized later with filtering at repository level
        var all = await _grades.GetByCourseIdAsync(0, cancellationToken); // placeholder to be replaced by reporting-specific repo method
        return Result.Ok(all);
    }
}


