using FluentResults;
using GradeService.Domain.Abstraction.Repositories;
using GradeService.Domain.Entities;
using MediatR;

namespace GradeService.Application.Queries.GetGradeById;

public class GetGradeByIdQueryHandler
    : IRequestHandler<GetGradeByIdQuery, Result<Grade>>
{
    private readonly IGradeRepository _grades;

    public GetGradeByIdQueryHandler(IGradeRepository grades)
    {
        _grades = grades;
    }

    public async Task<Result<Grade>> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
    {
        var grade = await _grades.GetByIdAsync(request.Id, cancellationToken);
        if (grade is null)
            return Result.Fail("Grade not found");

        return Result.Ok(grade);
    }
}


