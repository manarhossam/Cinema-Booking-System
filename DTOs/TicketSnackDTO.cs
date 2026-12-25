using System.Collections.Generic;

namespace Cinema_Seat_Booking.DTOs
{
    internal class TicketSnackDTO
    {
        public int TicketId { get; set; }

        public decimal TotalPrice { get; set; }

        public List<TicketSnackItemDTO> Items { get; set; } = new();
    }
}
