
using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.SEAT;
using Cinema_Seat_Booking.Services;

internal class CinemaData
{
    public List<Movie> Movies { get; private set; } = new();

    public List<Hall> Halls { get; private set; } = new();

    public List<Showtime> Showtimes { get; private set; } = new();

    public List<Customer> Customers { get; private set; } = new();

    public List<Book> Books { get; private set; } = new();

    public List<Payment> Payments { get; private set; } = new();

    public List<SeatHold> SeatHolds { get; private set; } = new();

    public List<TicketSnack> TicketSnacks { get; private set; } = new();

    public List<Refund> Refunds { get; private set; } = new();

    public List<Exchange> Exchanges { get; private set; } = new();

    public List<SnackCombo> SnackCombos { get; private set; } = new();

    public PricingService PricingService { get; set; }

    public RefundPolicy RefundPolicy { get; set; }

    public ExchangePolicy ExchangePolicy { get; set; }

    // Constructor with explicit settings
    public CinemaData(
        PricingService pricingService,
        RefundPolicy refundPolicy,
        ExchangePolicy exchangePolicy)
    {
        PricingService = pricingService
            ?? throw new ArgumentNullException(nameof(pricingService));

        RefundPolicy = refundPolicy
            ?? throw new ArgumentNullException(nameof(refundPolicy));

        ExchangePolicy = exchangePolicy
            ?? throw new ArgumentNullException(nameof(exchangePolicy));
    }

    // Default constructor used by JSON Mapper
    internal CinemaData()
    {
        RefundPolicy = new RefundPolicy(true);
        ExchangePolicy = new ExchangePolicy(true);
        PricingService = new PricingService(
            120m,
            150m,
            30m
        );
    }

    internal void ValidateRecords()
    {
        var tickets = Books.SelectMany(b => b.Tickets).ToList();
        static void Unique<T>(IEnumerable<T> keys, string label)
        {
            if (keys.GroupBy(k => k).Any(group => group.Count() > 1))
                throw new InvalidDataException($"Duplicate {label}.");
        }

        Unique(Movies.Select(x => x.Id), "movie ID");
        Unique(Halls.Select(x => x.Id), "hall ID");
        Unique(Showtimes.Select(x => x.Id), "showtime ID");
        Unique(Customers.Select(x => x.Id), "customer ID");
        Unique(Books.Select(x => x.BookingID), "booking ID");
        Unique(tickets.Select(t => t.TicketId), "ticket ID");
        Unique(tickets.Where(t => t.Status == TicketStatus.Active && t.Book.Status == Booking_Status.Confirmed)
            .Select(t => (t.Showtime.Id, t.Seat.SeatId)), "seat reservation");
        Unique(Payments.Select(p => p.PaymentId), "payment ID");
        Unique(Payments.Where(p => p.IsPaid).Select(p => p.Booking.BookingID), "paid booking");
        Unique(SeatHolds.Select(h => h.Id), "hold ID");
        Unique(SeatHolds.Where(h => h.Status == SeatHoldStatus.Active).Select(h => h.ShowSeat), "active hold");
        Unique(Refunds.Select(r => r.ID), "refund ID");
        Unique(Refunds.Where(r => r.Status != RefundStatus.Rejected).Select(r => r.Ticket.TicketId), "refund request");
        Unique(Exchanges.Select(e => e.ID), "exchange ID");
        Unique(SnackCombos.Select(s => s.ComboID), "combo ID");
        Unique(TicketSnacks.Select(s => s.Ticket.TicketId), "ticket snack order");
    }
}
