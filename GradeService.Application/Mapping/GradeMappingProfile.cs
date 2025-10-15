using AutoMapper;
using GradeService.Application.Commands.AddGrade;
using GradeService.Application.Commands.UpdateGrade;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;

namespace GradeService.Application.Mapping;

public class GradeMappingProfile : Profile
{
    public GradeMappingProfile()
    {
        CreateMap<AddGradeCommand, Grade>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, src => src.MapFrom(x => x.TeacherUserId));

        CreateMap<UpdateGradeCommand, Grade>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.StudentId, opt => opt.Ignore())
            .ForMember(dest => dest.CourseId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAtUtc, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedBy, src => src.MapFrom(x => x.TeacherUserId))
            .ForMember(dest => dest.Value, src => src.MapFrom(x => x.NewValue));
    }
}
