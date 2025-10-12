namespace GradeService.Domain.Entities;

public class Grade : BaseEntity<int>
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Value { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
