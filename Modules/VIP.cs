using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class VIP:SeatPricing
    {
        public VIP(decimal price) : base(price)
        {

        }

        public override decimal CalculatePrice()
        {
            return basePrice * 1.5m;
        }
    }
}
