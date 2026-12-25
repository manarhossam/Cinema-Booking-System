using System;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Modules
{
    internal enum ExchangeStatus
    {
        Pending,
        Completed,
        Declined
    }

    internal class Exchange
    {
        public int ID { get; private set; }

        public Ticket OldTicket { get; private set; }

        public Ticket? NewTicket { get; private set; }

        public Book? NewBooking { get; private set; }

        public ExchangePolicy ExchangePolicy { get; private set; }

        public decimal PriceDifference { get; private set; }

        public ExchangeStatus Status { get; private set; }

        public Exchange(
            int id,
            Ticket oldTicket,
            ExchangePolicy exchangePolicy)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            OldTicket = oldTicket ??
                throw new ArgumentNullException(nameof(oldTicket));

            ExchangePolicy = exchangePolicy ??
                throw new ArgumentNullException(nameof(exchangePolicy));

            if (oldTicket.Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "Only active tickets can be exchanged.");

            ID = id;
            Status = ExchangeStatus.Pending;
            PriceDifference = 0;
        }
        internal Exchange(
            int id,
            Ticket oldTicket,
            Ticket? newTicket,
            Book? newBooking,
            ExchangePolicy exchangePolicy,
            decimal priceDifference,
            ExchangeStatus status)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid exchange ID.");

            if (oldTicket == null)
                throw new ArgumentNullException(nameof(oldTicket));

            if (exchangePolicy == null)
                throw new ArgumentNullException(nameof(exchangePolicy));

            if (!Enum.IsDefined(typeof(ExchangeStatus), status))
                throw new ArgumentException("Invalid exchange status.");

            if (priceDifference < 0 && status != ExchangeStatus.Completed)
                throw new ArgumentException("Invalid price difference.");

            if (status == ExchangeStatus.Completed &&
                (newTicket == null || newBooking == null))
                throw new ArgumentException("Completed exchange must have a new ticket and booking.");

            if (newTicket != null && newBooking == null)
                throw new ArgumentException("New booking is required when new ticket exists.");

            if (newTicket != null &&
                !ReferenceEquals(newTicket.Book, newBooking))
                throw new ArgumentException("New ticket does not belong to new booking.");

            ID = id;
            OldTicket = oldTicket;
            NewTicket = newTicket;
            NewBooking = newBooking;
            ExchangePolicy = exchangePolicy;
            PriceDifference = priceDifference;
            Status = status;
        }

        public decimal CalculatePriceDifference(Ticket newTicket)
        {
            if (newTicket == null)
                throw new ArgumentNullException(nameof(newTicket));

            return newTicket.PurchasePrice - OldTicket.PurchasePrice;
        }

        public void CompleteExchange(
            Book? newBooking,
            Ticket newTicket)
        {
            if (Status != ExchangeStatus.Pending)
                throw new InvalidOperationException(
                    "Exchange has already been processed.");

            if (!ExchangePolicy.IsEnabled)
                throw new InvalidOperationException(
                    "Exchange policy is disabled.");

            if (newBooking == null)
                throw new ArgumentNullException(nameof(newBooking));

            if (newTicket == null)
                throw new ArgumentNullException(nameof(newTicket));

            if (newBooking == OldTicket.Book)
                throw new InvalidOperationException(
                    "New booking must be separate from the old booking.");

            if (newBooking.Customer.Id != OldTicket.Book.Customer.Id)
                throw new InvalidOperationException(
                    "New booking must belong to the same customer.");

            if (newTicket.Book != newBooking)
                throw new InvalidOperationException(
                    "New ticket does not belong to the new booking.");

            if (newTicket.Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "New ticket must be active.");

            if (newBooking.Status != Booking_Status.Confirmed)
                throw new InvalidOperationException(
                    "New booking must be confirmed first.");

            if (OldTicket.Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "Old ticket is no longer active.");

            if (OldTicket.Showtime.StartTime <= DateTime.Now)
                throw new InvalidOperationException(
                    "Old show has already started.");

            if (newTicket.Showtime.StartTime <= DateTime.Now)
                throw new InvalidOperationException(
                    "New show must be in the future.");

            PriceDifference = CalculatePriceDifference(newTicket);

            // Payment or refund settlement must succeed before this method.

            OldTicket.MarkAsExchanged();

            NewBooking = newBooking;
            NewTicket = newTicket;

            Status = ExchangeStatus.Completed;

            // Mark the old booking as exchanged only
            // if all its tickets have been exchanged.
            bool allTicketsExchanged = true;

            foreach (Ticket ticket in OldTicket.Book.Tickets)
            {
                if (ticket.Status == TicketStatus.Active)
                {
                    allTicketsExchanged = false;
                    break;
                }
            }

            if (allTicketsExchanged)
                OldTicket.Book.MarkAsExchanged();
        }

        public void DeclineExchange()
        {
            if (Status != ExchangeStatus.Pending)
                throw new InvalidOperationException(
                    "Exchange has already been processed.");

            Status = ExchangeStatus.Declined;
        }

        public override string ToString()
        {
            return
                $"Exchange ID: {ID}\n" +
                $"Old Ticket ID: {OldTicket.TicketId}\n" +
                $"New Ticket ID: {NewTicket?.TicketId}\n" +
                $"New Booking ID: {NewBooking?.BookingID}\n" +
                $"Price Difference: {PriceDifference}\n" +
                $"Status: {Status}";
        }
    }
}
