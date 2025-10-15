using AutoMapper;
using GradeService.Domain.Entities;
using GradeService.Domain.Models;
using Newtonsoft.Json;

namespace GradeService.Application.Mapping;

public class OutboxMessageMappingProfile : Profile
{
    public OutboxMessageMappingProfile()
    {
        CreateMap<GradeNotification, OutboxMessage>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => 0))
            .ForMember(dest => dest.UpdatedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.ProcessedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.ErrorMessage, opt => opt.Ignore())
            .ForMember(dest => dest.MessageType, opt => opt.MapFrom(src => "GradeNotification"))
            .ForMember(dest => dest.Payload, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src)))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => OutboxMessageStatus.Pending))
            .ForMember(dest => dest.RetryCount, opt => opt.MapFrom(src => 0));
    }
}
