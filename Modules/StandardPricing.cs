using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class StandardPricing: SeatPricing
    {
        public StandardPricing(decimal price) : base(price)
        {
        }

        public override decimal CalculatePrice()
        {
            return basePrice;
        }
    }
}
