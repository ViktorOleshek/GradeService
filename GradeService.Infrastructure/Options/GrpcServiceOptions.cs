namespace GradeService.Infrastructure.Options;

public class GrpcServiceOptions
{
    public const string SectionName = "GrpcServices";

    public string UserServiceUrl { get; set; } = string.Empty;
    public string CourseServiceUrl { get; set; } = string.Empty;
    public string AuthServiceUrl { get; set; } = string.Empty;
}
