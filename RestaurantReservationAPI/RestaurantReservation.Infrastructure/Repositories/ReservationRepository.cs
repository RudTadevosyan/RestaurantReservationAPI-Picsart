using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Interfaces;

namespace RestaurantReservation.Infrastructure.Repositories;

public class ReservationRepository : RepositoryBase<Reservation>, IReservationRepository
{
    public ReservationRepository(ReservationDbContext context) : base(context)
    { }
    public override async Task<Reservation?> GetByIdAsync(int id)
    {
        return await Context.Reservations
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.ReservationId == id);
    }
}