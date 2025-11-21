using AutoMapper;
using NotificationService.DTOs;
using NotificationService.Models;

namespace NotificationService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<SendNotificationRequest, Notification>()
               // .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Message))
               //.ForMember(dest => dest.To, opt => opt.MapFrom(src => src.To))
                .ForMember(dest => dest.Channel, opt => opt.MapFrom(src => src.Channel))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject));

            CreateMap<Notification, NotificationDto>();
        }
    }
}
