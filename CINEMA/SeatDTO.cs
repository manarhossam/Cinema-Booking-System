
using Cinema_Seat_Booking.SEAT;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{
    internal class SeatDTO
    {
        public required string SeatId { get; set; }
        public required string Row { get; set; }
        public int SeatNum { get; set; }
        public SeatDirection Direction { get; set; }
        public SeatType Type { get; set; }
        public bool IsWheelchair { get; set; }
        public int? PairId { get; set; }
    }
}
