using System.ComponentModel.DataAnnotations;

namespace RestaurantReservation.Domain.Entities
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }
        public Guid UserId { get; set; }
        public int TableId { get; set; }
        public virtual Table Table { get; set; } = null!;
        public DateTime ReservationDate { get; set; }
        public StatusEnum Status { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
    }
}
