using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.DTOs;

internal class CinemaDataDTO
{
    public List<MovieDTO> Movies { get; set; } = new();
    public List<HallDTO> Halls { get; set; } = new();
    public List<ShowtimeDTO> Showtimes { get; set; } = new();
    public List<CustomerDTO> Customers { get; set; } = new();
    public List<BookDTO> Books { get; set; } = new();
    public List<TicketDTO> Tickets { get; set; } = new();
    public List<PaymentDTO> Payments { get; set; } = new();
    public List<SeatHoldDTO> SeatHolds { get; set; } = new();
    public List<RefundDTO> Refunds { get; set; } = new();
    public List<ExchangeDTO> Exchanges { get; set; } = new();
    public List<SnackComboDTO> SnackCombos { get; set; } = new();
    public List<TicketSnackDTO> TicketSnacks { get; set; } = new();

    public PricingServiceDTO? PricingService { get; set; }
    public RefundPolicyDTO? RefundPolicy { get; set; }
    public ExchangePolicyDTO? ExchangePolicy { get; set; }
}
