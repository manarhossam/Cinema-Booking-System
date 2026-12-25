using Cinema_Seat_Booking.Modules;
using System.Collections.Generic;

namespace Cinema_Seat_Booking.DTOs
{
    internal class BookDTO
    {
        public int BookingID { get; set; }
        public int CustomerID { get; set; }
        public int ShowtimeID { get; set; }
        public Booking_Status Status { get; set; }

        public List<int> TicketIDs { get; set; } = new();
    }
}
