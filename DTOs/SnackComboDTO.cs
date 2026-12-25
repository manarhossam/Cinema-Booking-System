using Cinema_Seat_Booking.Modules;

namespace Cinema_Seat_Booking.DTOs
{
    internal class SnackComboDTO
    {
        public int ComboID { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public SnackCombo_Availability Availability { get; set; }
    }
}
