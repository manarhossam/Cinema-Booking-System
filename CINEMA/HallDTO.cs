
using System.Collections.Generic;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{
    internal class HallDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public HallType Type { get; set; }

    }
}
