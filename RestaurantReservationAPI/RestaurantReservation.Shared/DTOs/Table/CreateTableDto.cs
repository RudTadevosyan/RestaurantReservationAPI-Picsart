namespace RestaurantReservation.Shared.DTOs.Table
{
    public class CreateTableDto
    {
        public int TableNumber { get; set; }
        public bool IsReserved { get; set; } = false;
    }
}
