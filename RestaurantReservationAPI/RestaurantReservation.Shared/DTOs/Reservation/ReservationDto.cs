using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.Shared.DTOs.Reservation
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public Guid UserId { get; set; }
        public int TableId { get; set; }
        public TableDto Table { get; set; } = null!;
        public DateTime ReservationDate { get; set; }
        public StatusEnumDto Status { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
    }
}
