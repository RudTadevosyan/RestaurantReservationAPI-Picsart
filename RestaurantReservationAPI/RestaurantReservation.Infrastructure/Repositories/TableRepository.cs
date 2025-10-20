using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Interfaces;

namespace RestaurantReservation.Infrastructure.Repositories;

public class TableRepository : RepositoryBase<Table>, ITableRepository
{
    public TableRepository(ReservationDbContext context) : base(context)
    { }
    
}