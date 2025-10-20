using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.Shared.DTOs.Reservation
{
    public class UpdateReservationDto
    {
        public int TableId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
