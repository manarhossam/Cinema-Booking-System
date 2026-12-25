using Cinema_Seat_Booking.Modules;

namespace Cinema_Seat_Booking.DTOs
{
    internal class TicketDTO
    {
        public int TicketId { get; set; }
        public int BookingID { get; set; }
        public required string SeatId { get; set; }
        public int ShowtimeID { get; set; }
        public decimal PurchasePrice { get; set; }
        public TicketStatus Status { get; set; }
    }
}
