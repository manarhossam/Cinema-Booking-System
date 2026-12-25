using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.Persistence;
using Cinema_Seat_Booking.SEAT;
using Cinema_Seat_Booking.Services;

internal static class Program
{
    static int Main()
    {
        var tests = new (string Name, Action<Fixture> Run)[]
        {
            ("Fresh repository and defaults", f => {
                Check(f.Data.Books.Count == 0 && f.Data.RefundPolicy.IsEnabled && f.Data.ExchangePolicy.IsEnabled);
            }),
            ("Hall layouts and independent show seats", f => {
                Check(f.Hall.Seats.Count == 108 && f.Vip.Seats.Count == 100);
                Check(f.Morning.ShowSeats.Select(s => s.Seat.SeatId).Distinct().Count() == 108);
                Check(f.Vip.Seats.Count(s => s.Type == SeatType.Couple) == 10);
                Check(f.Movie.TimesShown == 2);
            }),
            ("Schedule conflict and adjacent shows", f => {
                Throws<InvalidOperationException>(() => f.Manager.AddShowtime(
                    new Showtime(f.Movie.Id, 1, f.Start.AddMinutes(30), ShowPeriod.Morning)));
                f.Manager.AddShowtime(new Showtime(f.Movie.Id, 1, f.Start.AddHours(2), ShowPeriod.Evening));
                Check(f.Data.Showtimes.Count == 3);
            }),
            ("Morning, evening and VIP pricing", f => {
                var prices = f.Data.PricingService;
                Check(prices.CalculatePrice(f.Seat.Seat, f.Morning) == 120);
                Check(prices.CalculatePrice(f.Evening.ShowSeats[0].Seat, f.Evening) == 150);
                Check(prices.CalculatePrice(f.Evening.ShowSeats[1].Seat, f.Evening) == 180);
            }),
            ("Release and prevent double holds", f => {
                var hold = f.Hold();
                Throws<InvalidOperationException>(() => f.Hold(2));
                hold.Release();
                Check(f.Seat.Status == SeatStatus.Available && hold.Status == SeatHoldStatus.Released);
            }),
            ("Two-hour expiration and rebooking", f => {
                var hold = f.Hold();
                Throws<InvalidOperationException>(() => hold.Confirm(hold.ExpiresAt));
                f.Service.Hold(2, f.Customer, f.Seat, hold.ExpiresAt);
                Check(hold.Status == SeatHoldStatus.Expired && f.Seat.Status == SeatStatus.Held);
            }),
            ("Two-seat checkout and payment", f => {
                var a = f.Hold();
                var b = f.Hold(2, f.Morning.ShowSeats[2]);
                var book = f.Service.Checkout(1, 1, f.Now, (a, 1), (b, 2));
                Check(book.TicketCount == 2 && book.Status == Booking_Status.Confirmed);
                Check(f.Data.Payments.Single() is { IsPaid: true, Amount: 240 });
                Check(f.Morning.GetAvailableSeats().Count == 106);
                Throws<InvalidOperationException>(() => f.Hold(3));
            }),
            ("Invalid checkout leaves holds intact", f => {
                var a = f.Hold();
                var b = f.Hold(2, f.Evening.ShowSeats[1]);
                Throws<InvalidOperationException>(() => f.Service.Checkout(1, 1, f.Now, (a, 1), (b, 2)));
                Check(a.Status == SeatHoldStatus.Active && b.Status == SeatHoldStatus.Active && !f.Data.Payments.Any());
            }),
            ("Payment validation", f => {
                f.Buy();
                var p = f.Data.Payments.Single();
                Throws<InvalidOperationException>(p.Pay);
                Throws<InvalidOperationException>(() => p.Refund(121));
                Throws<ArgumentOutOfRangeException>(() => p.Refund(0));
                Check(p.RemainingAmount == 120);
            }),
            ("Full refund, duplicate prevention and resale", f => {
                var ticket = f.Buy();
                Check(f.Refund(ticket, 24).Amount == 120 && f.Data.Payments.Single().IsRefunded);
                Throws<InvalidOperationException>(() => f.Refund(ticket, 24, 2));
                Check(f.Data.Refunds.Count == 1 && f.Seat.Status == SeatStatus.Available);
                Check(f.Buy(2).Status == TicketStatus.Active);
            }),
            ("Partial refund and income", f => {
                var t = f.Buy();
                Check(f.Refund(t, 6).Amount == 60 && t.Status == TicketStatus.Cancelled);
                Check(f.Reports.GetHallIncomeReport().First() is { GrossIncome: 120, TotalRefunds: 60, NetIncome: 60 });
            }),
            ("Disabled policy and late refund", f => {
                var t = f.Buy();
                f.Data.RefundPolicy.SetEnabled(false);
                Check(f.Refund(t, 30).Status == RefundStatus.Rejected);
                f.Data.RefundPolicy.SetEnabled(true);
                Check(f.Refund(t, 5, 2).Status == RefundStatus.Rejected);
                Check(t.Status == TicketStatus.Active && f.Seat.Status == SeatStatus.Booked);
            }),
            ("Snack limits, availability and duplicates", f => {
                var order = new TicketSnack(f.Buy());
                order.AddSnack(f.Popcorn);
                Throws<InvalidOperationException>(() => order.AddSnack(f.Popcorn));
                f.Drink.UpdateAvailability(SnackCombo_Availability.Unavailable);
                Throws<InvalidOperationException>(() => order.AddSnack(f.Drink));
                f.Drink.UpdateAvailability(SnackCombo_Availability.Available);
                order.AddSnack(f.Drink);
                Throws<InvalidOperationException>(() => order.AddSnack(new SnackCombo(3, "Chips", 10, SnackCombo_Availability.Available)));
                Check(order.TotalPrice == 50);
            }),
            ("Snack exchange and refund at purchase price", f => {
                var order = new TicketSnack(f.Buy());
                order.AddSnack(f.Popcorn);
                f.Popcorn.UpdatePrice(99);
                order.ExchangeSnack(f.Popcorn, f.Drink);
                Check(order.TotalPrice == 20);
                f.Drink.UpdatePrice(40);
                order.RefundSnack(f.Drink);
                Check(order.TotalPrice == 0 && order.Items.Count == 0);
            }),
            ("Paid exchange and hall revenue", f => {
                var old = f.Buy();
                var next = f.Buy(2, f.Evening.ShowSeats[1]);
                var service = new ExchangeService(f.Data);
                var exchange = service.ExchangePaidTicket(1, old, next);
                Check(exchange.PriceDifference == 60 && old.Book.Status == Booking_Status.Exchanged);
                Check(f.Seat.Status == SeatStatus.Available && f.Reports.GetHallIncomeReport().Sum(h => h.NetIncome) == 180);
                Throws<InvalidOperationException>(() => service.ExchangePaidTicket(2, old, next));
                Check(f.Reload().Exchanges.Single().NewTicket?.TicketId == 2);
            }),
            ("Disabled exchange leaves payment intact", f => {
                f.Data.ExchangePolicy.SetEnabled(false);
                var old = f.Buy();
                var next = f.Buy(2, f.Evening.ShowSeats[1]);
                Throws<InvalidOperationException>(() => new ExchangeService(f.Data).ExchangePaidTicket(1, old, next));
                Check(f.Data.Payments.First().RemainingAmount == 120 && old.Status == TicketStatus.Active);
            }),
            ("Occupancy and best sellers", f => {
                var t = f.Buy();
                Check(f.Reports.GetShowOccupancyReport().First() is { BookedSeats: 1, OccupancyPercentage: 0.93 });
                Check(f.Reports.GetBestSellingMovies().Single().TicketsSold == 1);
                f.Refund(t, 30);
                Check(f.Reports.GetBestSellingMovies().Single().TicketsSold == 0);
            }),
            ("JSON references, snacks, holds and refunds", f => {
                var t = f.Buy();
                var snacks = new TicketSnack(t);
                f.Manager.AddSnackCombo(f.Popcorn);
                snacks.AddSnack(f.Popcorn);
                f.Manager.AddTicketSnack(snacks);
                f.Popcorn.UpdatePrice(50);
                f.Refund(t, 6);
                var loaded = f.Reload();
                var ticket = loaded.Books.Single().Tickets.Single();
                Check(ticket.Book == loaded.Books.Single() && ticket == loaded.Refunds.Single().Ticket);
                Check(loaded.Payments.Single().RemainingAmount == 60 && loaded.TicketSnacks.Single().TotalPrice == 30);
                Check(loaded.SeatHolds.Single().ShowSeat.Seat == ticket.Seat && loaded.Showtimes.First().GetAvailableSeats().Count == 108);
            }),
            ("Bad JSON and duplicate refunds", f => {
                File.WriteAllText(f.Path, "{bad");
                Throws<InvalidDataException>(() => f.Repository.Load());
                var refund = f.Refund(f.Buy(), 24);
                f.Data.Refunds.Add(refund);
                Throws<InvalidDataException>(f.Manager.SaveData);
                Check(File.ReadAllText(f.Path) == "{bad");
            }),
            ("Invalid inputs and referenced show removal", f => {
                Throws<ArgumentException>(() => new Customer(0, "", ""));
                Throws<ArgumentException>(() => new Movie("Movie", -1, "Test"));
                Throws<ArgumentException>(() => new Showtime(f.Movie.Id, 1, f.Start, ShowPeriod.Evening));
                f.Manager.AddBook(new Book(1, f.Customer, f.Morning));
                Check(!f.Manager.RemoveShowtime(f.Morning.Id));
            })
        };

        int failed = 0;
        foreach (var test in tests)
        {
            var directory = Directory.CreateTempSubdirectory("cinema-");
            try
            {
                test.Run(new Fixture(Path.Combine(directory.FullName, "cinemaData.json")));
                Console.WriteLine($"[PASS] {test.Name}");
            }
            catch (Exception error)
            {
                failed++;
                Console.Error.WriteLine($"[FAIL] {test.Name}\n{error}");
            }
            finally { directory.Delete(true); }
        }
        Console.WriteLine($"{tests.Length - failed}/{tests.Length} passed, {failed} failed.");
        return failed == 0 ? 0 : 1;
    }

    static void Check(bool condition, [System.Runtime.CompilerServices.CallerArgumentExpression("condition")] string? expression = null)
    {
        if (!condition) throw new Exception($"Failed assertion: {expression}");
    }

    static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception($"Expected {typeof(T).Name}");
    }
}
