using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetStudentGrades;

public class GetStudentGradesQueryHandler
    : IRequestHandler<GetStudentGradesQuery, Result<IReadOnlyList<Grade>>>
{
    private readonly IGradeRepository _grades;

    public GetStudentGradesQueryHandler(IGradeRepository grades)
    {
        _grades = grades;
    }

    public async Task<Result<IReadOnlyList<Grade>>> Handle(GetStudentGradesQuery request, CancellationToken cancellationToken)
    {
        var list = await _grades.GetByStudentIdAsync(request.StudentId, cancellationToken);
        return Result.Ok(list);
    }
}
