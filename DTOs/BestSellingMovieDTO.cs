using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.DTOs
{
    internal class BestSellingMovieDTO
    {
        public int MovieId { get; set; }
        public required string MovieTitle { get; set; }
        public int TicketsSold { get; set; }
    }
}
