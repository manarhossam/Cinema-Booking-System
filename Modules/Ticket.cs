using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class Ticket
    {
        private int ticketid;
        private Booking booking;
        private string seatnumber;
        private decimal price;

        public Ticket(int id, Booking booking, string seat, decimal price)
        {
            ticketid = id;
            this.booking = booking;
            seatnumber = seat;

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            this.price = price;
        }

        public decimal CalculatePrice()
        {
            return price;
        }

        public override string ToString()
        {
            return $"Ticket ID: {ticketid}\n" +
                   $"Booking: {booking}\n" +
                   $"Seat Number: {seatnumber}\n" +
                   $"Price: {CalculatePrice()}";
        }
    }
}
