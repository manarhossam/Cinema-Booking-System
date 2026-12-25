using System;
using System.Collections.Generic;
using System.Text;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Interfaces
{
    internal interface IDataRepository
    {
        public void Save(CinemaData Data);
        public CinemaData Load();
    }
}
