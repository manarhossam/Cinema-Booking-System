using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.DTOs
{
    internal class HallIncomeDTO
    {
        public int HallId { get; set; }
        public required string HallName { get; set; }
        public decimal GrossIncome { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal NetIncome { get; set; }
    }
}
