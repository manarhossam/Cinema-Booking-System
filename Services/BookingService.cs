using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.SEAT;

namespace Cinema_Seat_Booking.Services;

// Changes are made in memory. Call DataManager.SaveData after each operation.
internal sealed class BookingService(CinemaData data)
{
    public void ExpireHolds(DateTime now)
    {
        foreach (var hold in data.SeatHolds.Where(h => h.IsExpired(now)))
            hold.Expire(now);
    }

    public SeatHold Hold(int id, Customer customer, ShowSeat seat, DateTime now)
    {
        if (!data.Customers.Contains(customer) || !data.Showtimes.Contains(seat.Showtime)
            || !seat.Showtime.ShowSeats.Contains(seat))
            throw new InvalidOperationException("Unknown customer or show seat.");
        if (id <= 0 || data.SeatHolds.Any(h => h.Id == id))
            throw new ArgumentException("Invalid or duplicate hold ID.");
        if (now == DateTime.MinValue || now >= seat.Showtime.StartTime)
            throw new ArgumentException("Invalid hold time.");

        ExpireHolds(now);
        seat.Hold();
        var hold = new SeatHold(id, seat, customer, now);
        data.SeatHolds.Add(hold);
        return hold;
    }

    public Book Checkout(int bookingId, int paymentId, DateTime now,
        params (SeatHold Hold, int TicketId)[] selections)
    {
        if (selections.Length == 0 || selections.DistinctBy(x => x.Hold.ShowSeat).Count() != selections.Length)
            throw new ArgumentException("Choose at least one seat and no duplicates.");
        if (data.Books.Any(b => b.BookingID == bookingId) || data.Payments.Any(p => p.PaymentId == paymentId))
            throw new ArgumentException("Booking or payment ID already used.");

        var first = selections[0].Hold;
        var book = new Book(bookingId, first.Customer, first.ShowSeat.Showtime);
        foreach (var (hold, ticketId) in selections)
        {
            var seat = hold.ShowSeat;
            if (!data.SeatHolds.Contains(hold) || hold.Customer != first.Customer
                || seat.Showtime != book.Showtime || hold.Status != SeatHoldStatus.Active
                || seat.Status != SeatStatus.Held || now < hold.HeldAt
                || hold.IsExpired(now) || now >= book.Showtime.StartTime)
                throw new InvalidOperationException("Hold is invalid for this booking.");
            if (data.Books.SelectMany(b => b.Tickets).Any(t => t.TicketId == ticketId))
                throw new ArgumentException("Ticket ID already used.");

            decimal price = data.PricingService.CalculatePrice(seat.Seat, book.Showtime);
            book.AddTicket(new Ticket(ticketId, book, seat.Seat, price, book.Showtime, TicketStatus.Active));
        }

        var payment = new Payment(paymentId, book, book.Tickets.Sum(t => t.PurchasePrice));
        foreach (var selection in selections)
            selection.Hold.Confirm(now);
        book.ConfirmBooking();
        payment.Pay();
        data.Books.Add(book);
        data.Payments.Add(payment);
        return book;
    }
}
