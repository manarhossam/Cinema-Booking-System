using Cinema_Seat_Booking.Modules;

namespace Cinema_Seat_Booking.Services;

internal sealed class ExchangeService(CinemaData data)
{
    // The replacement has already been paid for. Credit the original ticket once.
    public Exchange ExchangePaidTicket(int id, Ticket original, Ticket replacement)
    {
        if (data.Exchanges.Any(e => e.ID == id || e.NewTicket == replacement ||
            (e.OldTicket == original && e.Status != ExchangeStatus.Declined)))
            throw new InvalidOperationException("Duplicate exchange.");
        if (data.Refunds.Any(r => r.Ticket == original && r.Status == RefundStatus.Pending))
            throw new InvalidOperationException("A refund is pending.");

        Payment PaidBooking(Ticket ticket)
        {
            if (!data.Books.Contains(ticket.Book) || !ticket.Book.Tickets.Contains(ticket)
                || ticket.Book.Status != Booking_Status.Confirmed)
                throw new InvalidOperationException("Unknown or unconfirmed ticket.");
            var payment = data.Payments.SingleOrDefault(p => p.Booking == ticket.Book && p.IsPaid);
            if (payment == null || ticket.PurchasePrice <= 0 || payment.RemainingAmount < ticket.PurchasePrice)
                throw new InvalidOperationException("Insufficient payment.");
            return payment;
        }

        var credit = PaidBooking(original);
        PaidBooking(replacement);
        var exchange = new Exchange(id, original, data.ExchangePolicy);
        exchange.CompleteExchange(replacement.Book, replacement);
        credit.Refund(original.PurchasePrice);
        data.Exchanges.Add(exchange);
        return exchange;
    }
}
