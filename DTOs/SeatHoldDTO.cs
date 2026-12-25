using Cinema_Seat_Booking.SEAT;
using System;

namespace Cinema_Seat_Booking.DTOs
{
    internal class SeatHoldDTO
    {
        public int Id { get; set; }
        public required string SeatId { get; set; }
        public int ShowtimeID { get; set; }
        public int CustomerID { get; set; }
        public DateTime HeldAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public SeatHoldStatus Status { get; set; }
    }
}
