using AutoMapper;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Shared.DTOs.Reservation;

namespace RestaurantReservation.Application.Helpers.MappingProfiles;

public class ReservationProfile : Profile
{
    public ReservationProfile()
    {
        CreateMap<Reservation, ReservationDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => (StatusEnumDto)src.Status))
            .ForMember(dest => dest.Table,
                opt => opt.MapFrom(src => src.Table));
        
        //From Dto -> entity
        
        CreateMap<ReservationDto, Reservation>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (StatusEnum)src.Status))
            .ForMember(dest => dest.Table, opt => opt.MapFrom(src => src.Table));


        CreateMap<CreateReservationDto, Reservation>();
        CreateMap<UpdateReservationDto, Reservation>();
    }
    
}