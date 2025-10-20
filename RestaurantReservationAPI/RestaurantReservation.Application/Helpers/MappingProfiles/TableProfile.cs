using AutoMapper;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.Application.Helpers.MappingProfiles;

public class TableProfile : Profile
{
    public TableProfile()
    {
        CreateMap<Table, TableDto>().ReverseMap();
        
        CreateMap<CreateTableDto, Table>();
        CreateMap<UpdateTableDto, Table>();
    }
}