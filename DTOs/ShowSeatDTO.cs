using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.SEAT;

namespace Cinema_Seat_Booking.DTOs
{
    internal class ShowSeatDTO
    {
        public required string SeatId { get; set; }
        public SeatStatus Status { get; set; }
    }
}
