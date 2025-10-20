using AutoMapper;
using UserService.Infrastructure.Entities;
using UserService.Shared.DTOs;

namespace UserService.Application.Helpers.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<RegisterDto, User>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));
        
        //no need for login and delete
    }
}