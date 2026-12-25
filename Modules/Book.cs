using Cinema_Seat_Booking.CINEMA;
using System;
using System.Collections.Generic;
using System.Linq;
using Cinema_Seat_Booking.Persistence;
namespace Cinema_Seat_Booking.Modules
{
    internal enum Booking_Status
    {
        Pending,
        Confirmed,
        Cancelled,
        Expired,
        Exchanged
    }

    internal class Book
    {
        public int BookingID { get; private set; }
        public Customer Customer { get; private set; }
        public Showtime Showtime { get; private set; }

        private readonly List<Ticket> tickets = new();

        public IReadOnlyList<Ticket> Tickets => tickets;

        public int TicketCount => tickets.Count;

        public Booking_Status Status { get; private set; }

        // Normal constructor
        public Book(int id, Customer customer, Showtime showtime)
        {
            ValidateBasicData(id, customer, showtime);

            BookingID = id;
            Customer = customer;
            Showtime = showtime;
            Status = Booking_Status.Pending;
        }

        // Restore constructor
        internal Book(
            int id,
            Customer customer,
            Showtime showtime,
            Booking_Status status)
        {
            ValidateBasicData(id, customer, showtime);

            if (!Enum.IsDefined(typeof(Booking_Status), status))
                throw new ArgumentException("Invalid booking status.");

            BookingID = id;
            Customer = customer;
            Showtime = showtime;
            Status = status;
        }

        private static void ValidateBasicData(
            int id,
            Customer customer,
            Showtime showtime)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid booking ID.");

            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (showtime == null)
                throw new ArgumentNullException(nameof(showtime));
        }

        // Used during normal booking
        public void AddTicket(Ticket ticket)
        {
            if (Status != Booking_Status.Pending)
                throw new InvalidOperationException(
                    "Tickets can only be added to pending bookings.");

            ValidateTicket(ticket);
            tickets.Add(ticket);
        }

        // Used only during restoration
        internal void RestoreTicket(Ticket ticket)
        {
            ValidateTicket(ticket);
            tickets.Add(ticket);
        }

        private void ValidateTicket(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (!ReferenceEquals(ticket.Book, this))
                throw new ArgumentException(
                    "Ticket belongs to another booking.");

            if (tickets.Any(x => x.Seat.SeatId == ticket.Seat.SeatId))
                throw new InvalidOperationException("Seat already added to booking.");

            if (tickets.Any(x => x.TicketId == ticket.TicketId))
                throw new InvalidOperationException(
                    "Ticket already exists in this booking.");
        }

        public void ConfirmBooking()
        {
            if (Status != Booking_Status.Pending)
                throw new InvalidOperationException(
                    "Only pending bookings can be confirmed.");

            if (tickets.Count == 0)
                throw new InvalidOperationException(
                    "Booking must contain at least one ticket.");

            Status = Booking_Status.Confirmed;
        }

        public void CancelBooking()
        {
            if (Status != Booking_Status.Pending &&
                Status != Booking_Status.Confirmed)
                throw new InvalidOperationException(
                    "Booking cannot be cancelled.");

            if (Status == Booking_Status.Confirmed)
                foreach (var ticket in tickets.Where(t => t.Status == TicketStatus.Active))
                    ticket.CancelTicket();
            Status = Booking_Status.Cancelled;
        }

        public void ExpireBooking()
        {
            if (Status != Booking_Status.Pending)
                throw new InvalidOperationException(
                    "Only pending bookings can expire.");

            Status = Booking_Status.Expired;
        }

        public void MarkAsExchanged()
        {
            if (Status != Booking_Status.Confirmed)
                throw new InvalidOperationException(
                    "Only confirmed bookings can be exchanged.");

            Status = Booking_Status.Exchanged;
        }
    }
}
