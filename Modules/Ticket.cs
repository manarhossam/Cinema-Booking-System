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
            // Validation
            if (id <= 0)
                throw new ArgumentException("Invalid Ticket ID.");

            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            if (string.IsNullOrWhiteSpace(seat))
                throw new ArgumentException("Invalid Seat Number.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

           
            ticketid = id;
            this.booking = booking;
            seatnumber = seat;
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
