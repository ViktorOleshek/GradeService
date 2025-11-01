using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetAllGrades;

public class GetAllGradesQueryHandler : IRequestHandler<GetAllGradesQuery, Result<IReadOnlyList<Grade>>>
{
    private readonly IGradeRepository _grades;

    public GetAllGradesQueryHandler(IGradeRepository grades)
    {
        _grades = grades;
    }

    public async Task<Result<IReadOnlyList<Grade>>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
    {
        var grades = await _grades.GetAllAsync(cancellationToken);
        if (grades.Count is 0)
            return Result.Fail("Grade not found");
        
        return Result.Ok((IReadOnlyList<Grade>)grades);
    }
}
