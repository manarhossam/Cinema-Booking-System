using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
 
    
        internal abstract class SeatPricing : PricingStrategy
        {
            protected decimal basePrice;

            public SeatPricing(decimal price)
            {
                if (price <= 0)
                    throw new ArgumentException("Price must be positive.");

                basePrice = price;
            }
        }
    }

