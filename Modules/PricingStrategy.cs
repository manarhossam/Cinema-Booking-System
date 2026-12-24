using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal  abstract class PricingStrategy
    {
       
            public abstract decimal CalculatePrice();
        
    }
}
