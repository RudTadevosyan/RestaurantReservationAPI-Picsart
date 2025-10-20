using RestaurantReservation.API.CustomMiddlewares;
using RestaurantReservation.Application.Helpers.MappingProfiles;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Application.Services;
using RestaurantReservation.Domain.Interfaces;
using RestaurantReservation.Infrastructure.Repositories;

namespace RestaurantReservation.API.Extensions;

public static class ServiceExtensions
{
    public static void AddDependencies(this IServiceCollection services)
    {
        //Repositories
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<ITableRepository, TableRepository>();
        
        //Services
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<ITableService, TableService>();
        services.AddScoped<IAuthClientService, AuthClientService>();
        
        //AutoMapper
        services.AddAutoMapper(_ => { }, typeof(ReservationProfile), typeof(TableProfile));
    }
}