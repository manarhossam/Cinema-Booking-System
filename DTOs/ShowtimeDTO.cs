using Cinema_Seat_Booking.CINEMA;
using System;
using System.Collections.Generic;

namespace Cinema_Seat_Booking.DTOs
{
    internal class ShowtimeDTO
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int HallId { get; set; }
        public DateTime StartTime { get; set; }
        public ShowPeriod Period { get; set; }

        public List<ShowSeatDTO> ShowSeats { get; set; } = new();
    }
}
