using Cinema_Seat_Booking.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class Booking
    {
      public int bookingid {  get; set; }
        private Customer customer;
        private DateTime showtime;
        public int numberoftickets { get; set; }
        private Booking_Status status;

        public Booking(int id,Customer customer,DateTime show)
        {
            bookingid = id;
            this.customer = customer;
            this.showtime = show;
            numberoftickets = 0;
            status = Booking_Status.Pending;


        }
        public void SelectTickets(int count)
        {
            if (count <= 0)
              
            throw new ArgumentException("Please,Enter Positvie number");
           numberoftickets=count;

           
        }
        public void ConfirmBooking()
        {
            if (numberoftickets <= 0)
                throw new InvalidOperationException("Please select tickets first.");

            if (status != Booking_Status.Pending)
                throw new InvalidOperationException("Booking cannot be confirmed.");

            status = Booking_Status.Confirmed;
        }
        public void CancelBooking()
        {
            if (status == Booking_Status.Cancelled)
                throw new InvalidOperationException("Booking is already cancelled.");

            status = Booking_Status.Cancelled;
        }
        public override string ToString()
        {
            return $"Booking ID: {bookingid}\n" +
                   $"Customer: {customer}\n" +
                   $"Show Time: {showtime}\n" +
                   $"Number Of Tickets: {numberoftickets}\n" +
                   $"Status: {status}";
        }

    }
}
