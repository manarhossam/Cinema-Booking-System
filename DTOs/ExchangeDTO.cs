using Cinema_Seat_Booking.Modules;

namespace Cinema_Seat_Booking.DTOs
{
    internal class ExchangeDTO
    {
        public int ID { get; set; }
        public int OldTicketID { get; set; }

        public int? NewTicketID { get; set; }
        public int? NewBookingID { get; set; }

        public decimal PriceDifference { get; set; }
        public ExchangeStatus Status { get; set; }
    }
}
