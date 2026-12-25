using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Interfaces;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.SEAT;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Seat_Booking.Persistence
{
    internal class DataManager
    {
        private readonly IDataRepository repository;

        public CinemaData Data { get; private set; } = new();


        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public DataManager(IDataRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(nameof(repository));

            Data = this.repository.Load() ?? new CinemaData();
        }


        // ==========================================
        // SAVE
        // ==========================================

        public void SaveData()
        {
            repository.Save(Data);
        }


        // ==========================================
        // GENERIC ADD
        // ==========================================

        private void AddObject<T, TKey>(
            List<T> list,
            T obj,
            Func<T, TKey> getId)
            where T : class
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));

            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            bool alreadyExists = list.Any(x =>
                EqualityComparer<TKey>.Default.Equals(
                    getId(x),
                    getId(obj)));

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    "Object already exists.");
            }

            list.Add(obj);
            try
            {
                Data.ValidateRecords();
                SaveData();
            }
            catch
            {
                list.Remove(obj);
                throw;
            }
        }


        // ==========================================
        // ADD CUSTOMER
        // ==========================================

        public void AddCustomer(Customer customer)
        {
            AddObject(
                Data.Customers,
                customer,
                x => x.Id);
        }


        // ==========================================
        // ADD MOVIE
        // ==========================================

        public void AddMovie(Movie movie)
        {
            AddObject(
                Data.Movies,
                movie,
                x => x.Id);
        }


        // ==========================================
        // ADD HALL
        // ==========================================

        public void AddHall(Hall hall)
        {
            AddObject(
                Data.Halls,
                hall,
                x => x.Id);
        }


        // ==========================================
        // ADD SHOWTIME
        // ==========================================

        public void AddShowtime(Showtime showtime)
        {
            if (showtime == null)
                throw new ArgumentNullException(nameof(showtime));

            if (GetShowtime(showtime.Id) != null)
            {
                throw new InvalidOperationException(
                    "Showtime already exists.");
            }

            Movie? movie = GetMovie(showtime.MovieId);

            if (movie == null)
            {
                throw new InvalidOperationException(
                    "Movie does not exist.");
            }

            Hall? hall = GetHall(showtime.HallId);

            if (hall == null)
            {
                throw new InvalidOperationException(
                    "Hall does not exist.");
            }

            // Prevent two shows from using the same hall
            // at exactly the same starting time.
            bool hallAlreadyReserved = Data.Showtimes.Any(s =>
                s.HallId == showtime.HallId &&
                s.StartTime < showtime.StartTime.AddMinutes(movie.Duration) &&
                showtime.StartTime < s.StartTime.AddMinutes(
                    Data.Movies.Single(m => m.Id == s.MovieId).Duration));

            if (hallAlreadyReserved)
            {
                throw new InvalidOperationException(
                    "This hall already has a showtime at this time.");
            }

            if (showtime.ShowSeats.Count > 0)
            {
                throw new InvalidOperationException(
                    "Showtime seats have already been initialized.");
            }

            // Create a ShowSeat for every seat in the hall.
            showtime.CreateShowSeats(hall);

            Data.Showtimes.Add(showtime);

            movie.IncrementTimesShown();

            SaveData();
        }


        // ==========================================
        // ADD BOOK
        // ==========================================

        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            Customer? customer = GetCustomer(book.Customer.Id);

            Showtime? showtime = GetShowtime(book.Showtime.Id);

            if (customer == null)
            {
                throw new InvalidOperationException(
                    "Customer does not exist.");
            }

            if (showtime == null)
            {
                throw new InvalidOperationException(
                    "Showtime does not exist.");
            }

            AddObject(
                Data.Books,
                book,
                x => x.BookingID);
        }


        // ==========================================
        // ADD PAYMENT
        // ==========================================

        public void AddPayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            Book? booking = GetBook(payment.Booking.BookingID);

            if (booking == null)
            {
                throw new InvalidOperationException(
                    "Booking does not exist.");
            }

            AddObject(
                Data.Payments,
                payment,
                x => x.PaymentId);
        }


        // ==========================================
        // ADD SEAT HOLD
        // ==========================================

        public void AddSeatHold(SeatHold seatHold)
        {
            if (seatHold == null)
                throw new ArgumentNullException(nameof(seatHold));

            Customer? customer = GetCustomer(seatHold.Customer.Id);

            if (customer == null)
            {
                throw new InvalidOperationException(
                    "Customer does not exist.");
            }

            Showtime? showtime = GetShowtime(
                seatHold.ShowSeat.Showtime.Id);

            if (showtime == null)
            {
                throw new InvalidOperationException(
                    "Showtime does not exist.");
            }

            ShowSeat? showSeat = GetShowSeat(
                showtime.Id,
                seatHold.ShowSeat.Seat.SeatId);

            if (showSeat == null)
            {
                throw new InvalidOperationException(
                    "Show seat does not exist.");
            }

            AddObject(
                Data.SeatHolds,
                seatHold,
                x => x.Id);
        }


        // ==========================================
        // ADD SNACK COMBO
        // ==========================================

        public void AddSnackCombo(SnackCombo snackCombo)
        {
            AddObject(
                Data.SnackCombos,
                snackCombo,
                x => x.ComboID);
        }


        // ==========================================
        // ADD TICKET SNACK
        // ==========================================

        public void AddTicketSnack(TicketSnack ticketSnack)
        {
            if (ticketSnack == null)
                throw new ArgumentNullException(nameof(ticketSnack));

            if (ticketSnack.Ticket == null)
            {
                throw new InvalidOperationException(
                    "Ticket snack must belong to a ticket.");
            }

            Ticket? ticket = GetTicket(
                ticketSnack.Ticket.TicketId);

            if (ticket == null)
            {
                throw new InvalidOperationException(
                    "Ticket does not exist.");
            }

            foreach (TicketSnackItem item in ticketSnack.Items)
            {
                if (item.Snack == null)
                {
                    throw new InvalidOperationException(
                        "Snack item is invalid.");
                }

                SnackCombo? snack = GetSnackCombo(
                    item.Snack.ComboID);

                if (snack == null)
                {
                    throw new InvalidOperationException(
                        "Snack combo does not exist.");
                }
            }

            // One TicketSnack record per ticket.
            AddObject(
                Data.TicketSnacks,
                ticketSnack,
                x => x.Ticket.TicketId);
        }


        // ==========================================
        // ADD REFUND
        // ==========================================

        public void AddRefund(Refund refund)
        {
            if (refund == null)
                throw new ArgumentNullException(nameof(refund));

            Ticket? ticket = GetTicket(refund.Ticket.TicketId);

            if (ticket == null)
            {
                throw new InvalidOperationException(
                    "Ticket does not exist.");
            }

            if (Data.RefundPolicy == null)
            {
                throw new InvalidOperationException(
                    "Refund policy has not been initialized.");
            }

            AddObject(
                Data.Refunds,
                refund,
                x => x.ID);
        }


        // ==========================================
        // ADD EXCHANGE
        // ==========================================

        public void AddExchange(Exchange exchange)
        {
            if (exchange == null)
                throw new ArgumentNullException(nameof(exchange));

            Ticket? oldTicket = GetTicket(
                exchange.OldTicket.TicketId);

            if (oldTicket == null)
            {
                throw new InvalidOperationException(
                    "Old ticket does not exist.");
            }

            if (exchange.NewTicket != null)
            {
                Ticket? newTicket = GetTicket(
                    exchange.NewTicket.TicketId);

                if (newTicket == null)
                {
                    throw new InvalidOperationException(
                        "New ticket does not exist.");
                }
            }

            if (exchange.NewBooking != null)
            {
                Book? newBooking = GetBook(
                    exchange.NewBooking.BookingID);

                if (newBooking == null)
                {
                    throw new InvalidOperationException(
                        "New booking does not exist.");
                }
            }

            if (Data.ExchangePolicy == null)
            {
                throw new InvalidOperationException(
                    "Exchange policy has not been initialized.");
            }

            AddObject(
                Data.Exchanges,
                exchange,
                x => x.ID);
        }


        // ==========================================
        // GENERIC GET
        // ==========================================

        private T? GetObject<T, TKey>(
            List<T> list,
            TKey id,
            Func<T, TKey> getId)
            where T : class
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));

            return list.FirstOrDefault(x =>
                EqualityComparer<TKey>.Default.Equals(
                    getId(x),
                    id));
        }


        // ==========================================
        // GET CUSTOMER
        // ==========================================

        public Customer? GetCustomer(int customerID)
        {
            return GetObject(
                Data.Customers,
                customerID,
                x => x.Id);
        }


        // ==========================================
        // GET MOVIE
        // ==========================================

        public Movie? GetMovie(int movieID)
        {
            return GetObject(
                Data.Movies,
                movieID,
                x => x.Id);
        }


        // ==========================================
        // GET HALL
        // ==========================================

        public Hall? GetHall(int hallID)
        {
            return GetObject(
                Data.Halls,
                hallID,
                x => x.Id);
        }


        // ==========================================
        // GET BOOK
        // ==========================================

        public Book? GetBook(int bookingID)
        {
            return GetObject(
                Data.Books,
                bookingID,
                x => x.BookingID);
        }


        // ==========================================
        // GET SHOWTIME
        // ==========================================

        public Showtime? GetShowtime(int showtimeID)
        {
            return GetObject(
                Data.Showtimes,
                showtimeID,
                x => x.Id);
        }


        // ==========================================
        // GET TICKET
        // ==========================================

        public Ticket? GetTicket(int ticketID)
        {
            return Data.Books
                .SelectMany(b => b.Tickets)
                .FirstOrDefault(t => t.TicketId == ticketID);
        }


        // ==========================================
        // GET PAYMENT
        // ==========================================

        public Payment? GetPayment(int paymentID)
        {
            return GetObject(
                Data.Payments,
                paymentID,
                x => x.PaymentId);
        }


        // ==========================================
        // GET SEAT HOLD
        // ==========================================

        public SeatHold? GetSeatHold(int holdID)
        {
            return GetObject(
                Data.SeatHolds,
                holdID,
                x => x.Id);
        }


        // ==========================================
        // GET REFUND
        // ==========================================

        public Refund? GetRefund(int refundID)
        {
            return GetObject(
                Data.Refunds,
                refundID,
                x => x.ID);
        }


        // ==========================================
        // GET EXCHANGE
        // ==========================================

        public Exchange? GetExchange(int exchangeID)
        {
            return GetObject(
                Data.Exchanges,
                exchangeID,
                x => x.ID);
        }


        // ==========================================
        // GET SNACK COMBO
        // ==========================================

        public SnackCombo? GetSnackCombo(int comboID)
        {
            return GetObject(
                Data.SnackCombos,
                comboID,
                x => x.ComboID);
        }


        // ==========================================
        // GET TICKET SNACK
        // ==========================================

        public TicketSnack? GetTicketSnack(int ticketID)
        {
            return GetObject(
                Data.TicketSnacks,
                ticketID,
                x => x.Ticket.TicketId);
        }


        // ==========================================
        // GET SHOW SEAT
        // ==========================================

        public ShowSeat? GetShowSeat(
            int showtimeID,
            string seatID)
        {
            if (string.IsNullOrWhiteSpace(seatID))
            {
                throw new ArgumentException(
                    "Invalid seat ID.",
                    nameof(seatID));
            }

            Showtime? showtime = GetShowtime(showtimeID);

            if (showtime == null)
            {
                throw new InvalidOperationException(
                    "Showtime does not exist.");
            }

            return showtime.ShowSeats.FirstOrDefault(
                s => s.Seat.SeatId == seatID);
        }


        // ==========================================
        // GENERIC REMOVE
        // ==========================================

        private void RemoveObject<T, TKey>(
            List<T> list,
            TKey id,
            Func<T, TKey> getId)
            where T : class
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));

            T? obj = GetObject(list, id, getId);

            if (obj == null)
            {
                throw new InvalidOperationException(
                    "Object does not exist.");
            }

            list.Remove(obj);

            SaveData();
        }


        // ==========================================
        // REMOVE MOVIE
        // ==========================================

        public void RemoveMovie(int movieID)
        {
            Movie? movie = GetMovie(movieID);

            if (movie == null)
            {
                throw new InvalidOperationException(
                    "Movie does not exist.");
            }

            bool hasShowtimes = Data.Showtimes.Any(
                s => s.MovieId == movieID);

            if (hasShowtimes)
            {
                throw new InvalidOperationException(
                    "Cannot remove a movie with existing showtimes.");
            }

            RemoveObject(
                Data.Movies,
                movieID,
                x => x.Id);
        }


        // ==========================================
        // REMOVE HALL
        // ==========================================

        public void RemoveHall(int hallID)
        {
            Hall? hall = GetHall(hallID);

            if (hall == null)
            {
                throw new InvalidOperationException(
                    "Hall does not exist.");
            }

            bool hasShowtimes = Data.Showtimes.Any(
                s => s.HallId == hallID);

            if (hasShowtimes)
            {
                throw new InvalidOperationException(
                    "Cannot remove a hall with existing showtimes.");
            }

            RemoveObject(
                Data.Halls,
                hallID,
                x => x.Id);
        }


        // ==========================================
        // REMOVE SHOWTIME
        // ==========================================

        public bool RemoveShowtime(int showtimeId)
        {
            Showtime? showtime = GetShowtime(showtimeId);

            if (showtime == null)
                return false;

            bool hasTickets = Data.Books.Any(b => b.Showtime.Id == showtimeId);

            if (hasTickets)
                return false;

            bool hasUnavailableSeats = showtime.ShowSeats.Any(
                ss => ss.Status != SeatStatus.Available);

            if (hasUnavailableSeats)
                return false;

            // Remove historical holds related to this showtime
            Data.SeatHolds.RemoveAll(
                h => h.ShowSeat.Showtime.Id == showtimeId);

            Data.Showtimes.Remove(showtime);

            SaveData();

            return true;
        }


        // ==========================================
        // REMOVE SNACK COMBO
        // ==========================================

        public void RemoveSnackCombo(int comboID)
        {
            SnackCombo? snackCombo = GetSnackCombo(comboID);

            if (snackCombo == null)
            {
                throw new InvalidOperationException(
                    "Snack combo does not exist.");
            }

            // Preserve historical purchase records.
            bool isUsed = Data.TicketSnacks.Any(
                ts => ts.Items.Any(
                    item => item.Snack.ComboID == comboID));

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "Cannot remove a snack combo that has been purchased.");
            }

            RemoveObject(
                Data.SnackCombos,
                comboID,
                x => x.ComboID);
        }
    }
}
