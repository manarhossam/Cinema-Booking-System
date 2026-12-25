using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.Persistence;
using Cinema_Seat_Booking.SEAT;
using Cinema_Seat_Booking.Services;

// Every test gets a separate repository and future showtimes.
internal sealed class Fixture
{
    public string Path { get; }
    public JsonRepository Repository { get; }
    public DataManager Manager { get; }
    public CinemaData Data => Manager.Data;
    public BookingService Service { get; }
    public ReportService Reports => new(Manager);
    public DateTime Now { get; } = DateTime.Now;
    public DateTime Start => Now.Date.AddDays(3).AddHours(10);
    public Movie Movie { get; } = new("Preview", 120, "Test screening");
    public Hall Hall { get; } = new(1, "A", HallType.Standard);
    public Hall Vip { get; } = new(2, "B", HallType.VIP);
    public Customer Customer { get; } = new(1, "Sample", "000000");
    public Showtime Morning { get; }
    public Showtime Evening { get; }
    public ShowSeat Seat => Morning.ShowSeats[1];
    public SnackCombo Popcorn { get; } = new(1, "Popcorn", 30, SnackCombo_Availability.Available);
    public SnackCombo Drink { get; } = new(2, "Drink", 20, SnackCombo_Availability.Available);

    public Fixture(string path)
    {
        Path = path;
        Repository = new JsonRepository(path);
        Manager = new DataManager(Repository);
        Service = new BookingService(Data);
        Manager.AddMovie(Movie);
        Manager.AddHall(Hall);
        Manager.AddHall(Vip);
        Manager.AddCustomer(Customer);
        Morning = new Showtime(Movie.Id, Hall.Id, Start, ShowPeriod.Morning);
        Evening = new Showtime(Movie.Id, Vip.Id, Start.AddHours(8), ShowPeriod.Evening);
        Manager.AddShowtime(Morning);
        Manager.AddShowtime(Evening);
    }

    public SeatHold Hold(int id = 1, ShowSeat? seat = null) =>
        Service.Hold(id, Customer, seat ?? Seat, Now);

    public Ticket Buy(int id = 1, ShowSeat? seat = null) =>
        Service.Checkout(id, id, Now, (Hold(id, seat), id)).Tickets.Single();

    public Refund Refund(Ticket ticket, int hours, int id = 1) =>
        new RefundService().CreateAndProcessRefund(Data, id, ticket,
            ticket.Showtime.StartTime, ticket.Showtime.StartTime.AddHours(-hours));

    public CinemaData Reload()
    {
        Manager.SaveData();
        return Repository.Load();
    }
}
