namespace GradeService.Infrastructure.Options;

public class GrpcServiceOptions
{
    public const string SectionName = "GrpcServices";

    public string UserServiceUrl { get; set; }
    public string CourseServiceUrl { get; set; }
}
