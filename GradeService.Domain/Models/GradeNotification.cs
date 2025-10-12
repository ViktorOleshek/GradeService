namespace GradeService.Domain.Models;

public class GradeNotification
{
    public string StudentEmail { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string GradeValue { get; set; } = string.Empty;
    public string? PreviousGradeValue { get; set; }
    public DateTime Date { get; set; }
    public NotificationType Type { get; set; }
}
