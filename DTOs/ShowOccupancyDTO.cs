using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.DTOs
{
    internal class ShowOccupancyDTO
    {
        public int ShowtimeId { get; set; }
        public required string MovieTitle { get; set; }
        public required string HallName { get; set; }
        public int TotalSeats { get; set; }
        public int BookedSeats { get; set; }
        public double OccupancyPercentage { get; set; }
    }
}
