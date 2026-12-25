using Cinema_Seat_Booking.Modules;

namespace Cinema_Seat_Booking.DTOs
{
    internal class RefundDTO
    {
        public int ID { get; set; }
        public int TicketID { get; set; }
        public decimal Amount { get; set; }
        public RefundStatus Status { get; set; }
    }
}
