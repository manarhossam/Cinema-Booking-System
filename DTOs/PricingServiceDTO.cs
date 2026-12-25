using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.DTOs
{
    internal class PricingServiceDTO
    {
        public decimal MorningPrice { get; set; }

        public decimal EveningPrice { get; set; }

        public decimal GoldExtra { get; set; }
    }
}
