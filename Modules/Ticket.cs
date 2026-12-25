using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.SEAT;
using System;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Modules
{
    internal enum TicketStatus
    {
        Active,
        Cancelled,
        Exchanged
    }

    internal class Ticket
    {
        public int TicketId { get; private set; }
        public Book Book { get; private set; }
        public Seat Seat { get; private set; }
        public Showtime Showtime { get; private set; }
        public decimal PurchasePrice { get; private set; }
        public TicketStatus Status { get; private set; }

        public Ticket(
            int id,
            Book book,
            Seat seat,
            decimal price,
            Showtime showtime,
            TicketStatus status)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ticket ID.");

            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (seat == null)
                throw new ArgumentNullException(nameof(seat));

            if (showtime == null)
                throw new ArgumentNullException(nameof(showtime));

            if (price < 0)
                throw new ArgumentException("Invalid ticket price.");

            if (!Enum.IsDefined(typeof(TicketStatus), status))
                throw new ArgumentException("Invalid ticket status.");

            if (book.Showtime.Id != showtime.Id)
                throw new ArgumentException(
                    "Ticket showtime does not match booking showtime.");

            if (seat.Hall.Id != showtime.HallId)
                throw new ArgumentException(
                    "Seat does not belong to the showtime hall.");

            TicketId = id;
            Book = book;
            Seat = seat;
            Showtime = showtime;
            PurchasePrice = price;
            Status = status;
        }

        private void ReleaseSeat()
        {
            if (Book.Status != Booking_Status.Confirmed || !Book.Tickets.Contains(this))
                throw new InvalidOperationException("Ticket must be confirmed.");
            Showtime.ShowSeats.Single(s => s.Seat == Seat).CancelBooking();
        }

        public void MarkAsExchanged()
        {
            if (Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "Only active tickets can be exchanged.");

            ReleaseSeat();
            Status = TicketStatus.Exchanged;
        }

        public void CancelTicket()
        {
            if (Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "Only active tickets can be cancelled.");

            ReleaseSeat();
            Status = TicketStatus.Cancelled;
        }
    }
}
