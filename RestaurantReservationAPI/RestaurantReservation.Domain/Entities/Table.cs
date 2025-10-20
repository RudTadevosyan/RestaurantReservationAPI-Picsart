using System.ComponentModel.DataAnnotations;

namespace RestaurantReservation.Domain.Entities
{
    public class Table
    {
        [Key]
        public int TableId { get; set; }
        public int TableNumber { get; set; }
        public bool IsReserved { get; set; } = false;
    }
}
