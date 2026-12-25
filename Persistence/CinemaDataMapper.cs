
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.Services;

using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.SEAT;
using Cinema_Seat_Booking.DTOs;


namespace Cinema_Seat_Booking.Persistence
{
    internal static class CinemaDataMapper
    {
        // ==========================================
        // DOMAIN -> DTO
        // ==========================================

        public static CinemaDataDTO ToDTO(CinemaData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            return new CinemaDataDTO
            {
                Movies = data.Movies.Select(ToDTO).ToList(),
                Halls = data.Halls.Select(ToDTO).ToList(),
                Showtimes = data.Showtimes.Select(ToDTO).ToList(),

                Customers = data.Customers.Select(ToDTO).ToList(),
                Books = data.Books.Select(ToDTO).ToList(),

                Tickets = data.Books
                    .SelectMany(book => book.Tickets)
                    .Select(ToDTO)
                    .ToList(),

                Payments = data.Payments.Select(ToDTO).ToList(),
                SeatHolds = data.SeatHolds.Select(ToDTO).ToList(),

                SnackCombos = data.SnackCombos.Select(ToDTO).ToList(),
                TicketSnacks = data.TicketSnacks.Select(ToDTO).ToList(),

                Refunds = data.Refunds.Select(ToDTO).ToList(),
                Exchanges = data.Exchanges.Select(ToDTO).ToList(),

                PricingService = data.PricingService == null
                    ? null
                    : ToDTO(data.PricingService),

                RefundPolicy = data.RefundPolicy == null
                    ? null
                    : ToDTO(data.RefundPolicy),

                ExchangePolicy = data.ExchangePolicy == null
                    ? null
                    : ToDTO(data.ExchangePolicy)
            };
        }


        // ==========================================
        // DTO -> DOMAIN
        // ==========================================

        public static CinemaData ToDomain(CinemaDataDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            CinemaData data = new CinemaData();

            // --------------------------------------
            // 1. Movies
            // --------------------------------------

            foreach (MovieDTO movieDTO in
                     dto.Movies ?? new List<MovieDTO>())
            {
                data.Movies.Add(ToDomain(movieDTO));
            }


            // --------------------------------------
            // 2. Halls
            // --------------------------------------

            foreach (HallDTO hallDTO in
                     dto.Halls ?? new List<HallDTO>())
            {
                data.Halls.Add(ToDomain(hallDTO));
            }


            // --------------------------------------
            // 3. Showtimes and ShowSeats
            // --------------------------------------

            foreach (ShowtimeDTO showtimeDTO in
                     dto.Showtimes ?? new List<ShowtimeDTO>())
            {
                FindRequired(
                    data.Movies,
                    m => m.Id == showtimeDTO.MovieId,
                    $"Movie {showtimeDTO.MovieId} was not found.");

                Hall hall = FindRequired(
                    data.Halls,
                    h => h.Id == showtimeDTO.HallId,
                    $"Hall {showtimeDTO.HallId} was not found.");

                Showtime showtime = ToDomain(showtimeDTO, hall);

                data.Showtimes.Add(showtime);
            }


            // --------------------------------------
            // 4. Customers
            // --------------------------------------

            foreach (CustomerDTO customerDTO in
                     dto.Customers ?? new List<CustomerDTO>())
            {
                data.Customers.Add(ToDomain(customerDTO));
            }


            // --------------------------------------
            // 5. Books
            // --------------------------------------

            foreach (BookDTO bookDTO in
                     dto.Books ?? new List<BookDTO>())
            {
                Customer customer = FindRequired(
                    data.Customers,
                    c => c.Id == bookDTO.CustomerID,
                    $"Customer {bookDTO.CustomerID} was not found.");

                Showtime showtime = FindRequired(
                    data.Showtimes,
                    s => s.Id == bookDTO.ShowtimeID,
                    $"Showtime {bookDTO.ShowtimeID} was not found.");

                Book book = ToDomain(bookDTO, customer, showtime);

                data.Books.Add(book);
            }


            // --------------------------------------
            // 6. Tickets
            // --------------------------------------

            foreach (TicketDTO ticketDTO in
                     dto.Tickets ?? new List<TicketDTO>())
            {
                Book book = FindRequired(
                    data.Books,
                    b => b.BookingID == ticketDTO.BookingID,
                    $"Booking {ticketDTO.BookingID} was not found.");

                Showtime showtime = FindRequired(
                    data.Showtimes,
                    s => s.Id == ticketDTO.ShowtimeID,
                    $"Showtime {ticketDTO.ShowtimeID} was not found.");

                if (book.Showtime.Id != showtime.Id)
                {
                    throw new InvalidDataException(
                        $"Ticket {ticketDTO.TicketId} has a different showtime from its booking.");
                }

                ShowSeat showSeat = FindRequired(
                    showtime.ShowSeats,
                    ss => ss.Seat.SeatId == ticketDTO.SeatId,
                    $"Seat {ticketDTO.SeatId} was not found in showtime {ticketDTO.ShowtimeID}.");

                Ticket ticket = ToDomain(ticketDTO, book, showSeat);

                book.RestoreTicket(ticket);
            }


            // Validate saved TicketIDs

            foreach (BookDTO bookDTO in
                     dto.Books ?? new List<BookDTO>())
            {
                Book book = FindRequired(
                    data.Books,
                    b => b.BookingID == bookDTO.BookingID,
                    $"Booking {bookDTO.BookingID} was not found.");

                List<int> savedTicketIDs =
                    bookDTO.TicketIDs ?? new List<int>();

                List<int> restoredTicketIDs = book.Tickets
                    .Select(t => t.TicketId)
                    .OrderBy(id => id)
                    .ToList();

                if (!savedTicketIDs.OrderBy(id => id)
                    .SequenceEqual(restoredTicketIDs))
                {
                    throw new InvalidDataException(
                        $"Ticket list does not match booking {bookDTO.BookingID}.");
                }
            }


            // --------------------------------------
            // 7. Settings and Policies
            // --------------------------------------

            if (dto.PricingService != null)
            {
                data.PricingService =
                    ToDomain(dto.PricingService);
            }

            // Restore Refund Policy before Refunds.

            if (dto.RefundPolicy != null)
            {
                data.RefundPolicy =
                    ToDomain(dto.RefundPolicy);
            }
            else if (dto.Refunds != null && dto.Refunds.Count > 0)
            {
                // Backward compatibility for old JSON files.
                data.RefundPolicy = new RefundPolicy(true);
            }

            // Restore Exchange Policy before Exchanges.

            if (dto.ExchangePolicy != null)
            {
                data.ExchangePolicy =
                    ToDomain(dto.ExchangePolicy);
            }
            else if (dto.Exchanges != null && dto.Exchanges.Count > 0)
            {
                data.ExchangePolicy = new ExchangePolicy(true);
            }


            // --------------------------------------
            // 8. Payments
            // --------------------------------------

            foreach (PaymentDTO paymentDTO in
                     dto.Payments ?? new List<PaymentDTO>())
            {
                Book book = FindRequired(
                    data.Books,
                    b => b.BookingID == paymentDTO.BookingID,
                    $"Booking {paymentDTO.BookingID} was not found for payment.");

                data.Payments.Add(ToDomain(paymentDTO, book));
            }


            // --------------------------------------
            // 9. Seat Holds
            // --------------------------------------

            foreach (SeatHoldDTO holdDTO in
                     dto.SeatHolds ?? new List<SeatHoldDTO>())
            {
                Customer customer = FindRequired(
                    data.Customers,
                    c => c.Id == holdDTO.CustomerID,
                    $"Customer {holdDTO.CustomerID} was not found for seat hold.");

                Showtime showtime = FindRequired(
                    data.Showtimes,
                    s => s.Id == holdDTO.ShowtimeID,
                    $"Showtime {holdDTO.ShowtimeID} was not found for seat hold.");

                ShowSeat showSeat = FindRequired(
                    showtime.ShowSeats,
                    ss => ss.Seat.SeatId == holdDTO.SeatId,
                    $"Seat {holdDTO.SeatId} was not found for seat hold.");

                data.SeatHolds.Add(
                    ToDomain(holdDTO, showSeat, customer));
            }


            // --------------------------------------
            // 10. Snack Combos
            // --------------------------------------

            foreach (SnackComboDTO snackDTO in
                     dto.SnackCombos ?? new List<SnackComboDTO>())
            {
                data.SnackCombos.Add(ToDomain(snackDTO));
            }


            // --------------------------------------
            // 11. Ticket Snacks
            // --------------------------------------

            foreach (TicketSnackDTO ticketSnackDTO in
                     dto.TicketSnacks ?? new List<TicketSnackDTO>())
            {
                Ticket ticket = FindRequired(
                    data.Books.SelectMany(b => b.Tickets),
                    t => t.TicketId == ticketSnackDTO.TicketId,
                    $"Ticket {ticketSnackDTO.TicketId} was not found for ticket snacks.");

                TicketSnack ticketSnack = new TicketSnack(ticket);

                foreach (TicketSnackItemDTO itemDTO in
                         ticketSnackDTO.Items ?? new List<TicketSnackItemDTO>())
                {
                    SnackCombo snack = FindRequired(
                        data.SnackCombos,
                        s => s.ComboID == itemDTO.SnackComboId,
                        $"Snack combo {itemDTO.SnackComboId} was not found.");

                    ticketSnack.RestoreItem(
                        snack,
                        itemDTO.PurchasePrice);
                }

                if (ticketSnack.TotalPrice != ticketSnackDTO.TotalPrice)
                {
                    throw new InvalidDataException(
                        $"Ticket snack total does not match for ticket {ticketSnackDTO.TicketId}.");
                }

                data.TicketSnacks.Add(ticketSnack);
            }


            // --------------------------------------
            // 12. Refunds
            // --------------------------------------

            foreach (RefundDTO refundDTO in
                     dto.Refunds ?? new List<RefundDTO>())
            {
                Ticket ticket = FindRequired(
                    data.Books.SelectMany(b => b.Tickets),
                    t => t.TicketId == refundDTO.TicketID,
                    $"Ticket {refundDTO.TicketID} was not found for refund.");

                if (data.RefundPolicy == null)
                {
                    throw new InvalidDataException(
                        "Refund policy is missing.");
                }

                data.Refunds.Add(
                    ToDomain(
                        refundDTO,
                        ticket,
                        data.RefundPolicy));
            }


            // --------------------------------------
            // 13. Exchanges
            // --------------------------------------

            foreach (ExchangeDTO exchangeDTO in
                     dto.Exchanges ?? new List<ExchangeDTO>())
            {
                Ticket oldTicket = FindRequired(
                    data.Books.SelectMany(b => b.Tickets),
                    t => t.TicketId == exchangeDTO.OldTicketID,
                    $"Old ticket {exchangeDTO.OldTicketID} was not found.");

                Ticket? newTicket = null;
                Book? newBooking = null;

                if (exchangeDTO.NewTicketID.HasValue)
                {
                    newTicket = FindRequired(
                        data.Books.SelectMany(b => b.Tickets),
                        t => t.TicketId == exchangeDTO.NewTicketID.Value,
                        $"New ticket {exchangeDTO.NewTicketID.Value} was not found.");
                }

                if (exchangeDTO.NewBookingID.HasValue)
                {
                    newBooking = FindRequired(
                        data.Books,
                        b => b.BookingID == exchangeDTO.NewBookingID.Value,
                        $"New booking {exchangeDTO.NewBookingID.Value} was not found.");
                }

                if (data.ExchangePolicy == null)
                {
                    throw new InvalidDataException(
                        "Exchange policy is missing.");
                }

                data.Exchanges.Add(
                    ToDomain(
                        exchangeDTO,
                        oldTicket,
                        newTicket,
                        newBooking,
                        data.ExchangePolicy));
            }

            data.ValidateRecords();
            return data;
        }


        // ==========================================
        // HELPER
        // ==========================================

        private static T FindRequired<T>(
            IEnumerable<T> collection,
            Func<T, bool> predicate,
            string errorMessage) where T : class
        {
            T? result = collection.FirstOrDefault(predicate);

            if (result == null)
                throw new InvalidDataException(errorMessage);

            return result;
        }


        // ==========================================
        // MOVIE
        // ==========================================

        private static MovieDTO ToDTO(Movie movie)
        {
            return new MovieDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Duration = movie.Duration,
                Description = movie.Description,
                TimesShown = movie.TimesShown
            };
        }

        private static Movie ToDomain(MovieDTO dto)
        {
            return new Movie(
                dto.Id,
                dto.Title,
                dto.Duration,
                dto.Description,
                dto.TimesShown);
        }


        // ==========================================
        // HALL
        // ==========================================

        private static HallDTO ToDTO(Hall hall)
        {
            return new HallDTO
            {
                Id = hall.Id,
                Name = hall.Name,
                Type = hall.Type
            };
        }

        private static Hall ToDomain(HallDTO dto)
        {
            return new Hall(
                dto.Id,
                dto.Name,
                dto.Type);
        }


        // ==========================================
        // SHOWTIME
        // ==========================================

        private static ShowtimeDTO ToDTO(Showtime showtime)
        {
            return new ShowtimeDTO
            {
                Id = showtime.Id,
                MovieId = showtime.MovieId,
                HallId = showtime.HallId,
                StartTime = showtime.StartTime,
                Period = showtime.Period,

                ShowSeats = showtime.ShowSeats
                    .Select(ToDTO)
                    .ToList()
            };
        }

        private static Showtime ToDomain(
            ShowtimeDTO dto,
            Hall hall)
        {
            Showtime showtime = new Showtime(
                dto.Id,
                dto.MovieId,
                dto.HallId,
                dto.StartTime,
                dto.Period);

            showtime.RestoreShowSeats(
                hall,
                dto.ShowSeats ?? new List<ShowSeatDTO>());

            return showtime;
        }


        // ==========================================
        // SHOW SEAT
        // ==========================================

        private static ShowSeatDTO ToDTO(ShowSeat showSeat)
        {
            return new ShowSeatDTO
            {
                SeatId = showSeat.Seat.SeatId,
                Status = showSeat.Status
            };
        }


        // ==========================================
        // CUSTOMER
        // ==========================================

        private static CustomerDTO ToDTO(Customer customer)
        {
            return new CustomerDTO
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber
            };
        }

        private static Customer ToDomain(CustomerDTO dto)
        {
            return new Customer(
                dto.Id,
                dto.Name,
                dto.PhoneNumber);
        }


        // ==========================================
        // BOOK
        // ==========================================

        private static BookDTO ToDTO(Book book)
        {
            return new BookDTO
            {
                BookingID = book.BookingID,
                CustomerID = book.Customer.Id,
                ShowtimeID = book.Showtime.Id,
                Status = book.Status,

                TicketIDs = book.Tickets
                    .Select(t => t.TicketId)
                    .ToList()
            };
        }

        private static Book ToDomain(
            BookDTO dto,
            Customer customer,
            Showtime showtime)
        {
            return new Book(
                dto.BookingID,
                customer,
                showtime,
                dto.Status);
        }


        // ==========================================
        // TICKET
        // ==========================================

        private static TicketDTO ToDTO(Ticket ticket)
        {
            return new TicketDTO
            {
                TicketId = ticket.TicketId,
                BookingID = ticket.Book.BookingID,
                SeatId = ticket.Seat.SeatId,
                ShowtimeID = ticket.Showtime.Id,
                PurchasePrice = ticket.PurchasePrice,
                Status = ticket.Status
            };
        }

        private static Ticket ToDomain(
            TicketDTO dto,
            Book book,
            ShowSeat showSeat)
        {
            return new Ticket(
                dto.TicketId,
                book,
                showSeat.Seat,
                dto.PurchasePrice,
                book.Showtime,
                dto.Status);
        }


        // ==========================================
        // PAYMENT
        // ==========================================

        private static PaymentDTO ToDTO(Payment payment)
        {
            return new PaymentDTO
            {
                PaymentId = payment.PaymentId,
                BookingID = payment.Booking.BookingID,
                Amount = payment.Amount,
                IsPaid = payment.IsPaid,
                IsRefunded = payment.IsRefunded,
                RefundedAmount = payment.RefundedAmount
            };
        }

        private static Payment ToDomain(
            PaymentDTO dto,
            Book book)
        {
            return new Payment(
                dto.PaymentId,
                book,
                dto.Amount,
                dto.IsPaid,
                dto.IsRefunded,
                dto.RefundedAmount);
        }


        // ==========================================
        // SEAT HOLD
        // ==========================================

        private static SeatHoldDTO ToDTO(SeatHold hold)
        {
            return new SeatHoldDTO
            {
                Id = hold.Id,
                SeatId = hold.ShowSeat.Seat.SeatId,
                ShowtimeID = hold.ShowSeat.Showtime.Id,
                CustomerID = hold.Customer.Id,
                HeldAt = hold.HeldAt,
                ExpiresAt = hold.ExpiresAt,
                Status = hold.Status
            };
        }

        private static SeatHold ToDomain(
            SeatHoldDTO dto,
            ShowSeat showSeat,
            Customer customer)
        {
            return new SeatHold(
                dto.Id,
                showSeat,
                customer,
                dto.HeldAt,
                dto.ExpiresAt,
                dto.Status);
        }


        // ==========================================
        // SNACK COMBO
        // ==========================================

        private static SnackComboDTO ToDTO(SnackCombo snack)
        {
            return new SnackComboDTO
            {
                ComboID = snack.ComboID,
                Name = snack.Name,
                Price = snack.Price,
                Availability = snack.Availability
            };
        }

        private static SnackCombo ToDomain(SnackComboDTO dto)
        {
            return new SnackCombo(
                dto.ComboID,
                dto.Name,
                dto.Price,
                dto.Availability);
        }


        // ==========================================
        // TICKET SNACK
        // ==========================================

        private static TicketSnackDTO ToDTO(TicketSnack ticketSnack)
        {
            return new TicketSnackDTO
            {
                TicketId = ticketSnack.Ticket.TicketId,
                TotalPrice = ticketSnack.TotalPrice,

                Items = ticketSnack.Items
                    .Select(item => new TicketSnackItemDTO
                    {
                        SnackComboId = item.Snack.ComboID,
                        PurchasePrice = item.PurchasePrice
                    })
                    .ToList()
            };
        }


        // ==========================================
        // REFUND
        // ==========================================

        private static RefundDTO ToDTO(Refund refund)
        {
            return new RefundDTO
            {
                ID = refund.ID,
                TicketID = refund.Ticket.TicketId,
                Amount = refund.Amount,
                Status = refund.Status
            };
        }

        private static Refund ToDomain(
            RefundDTO dto,
            Ticket ticket,
            RefundPolicy policy)
        {
            return new Refund(
                dto.ID,
                ticket,
                policy,
                dto.Amount,
                dto.Status);
        }


        // ==========================================
        // EXCHANGE
        // ==========================================

        private static ExchangeDTO ToDTO(Exchange exchange)
        {
            return new ExchangeDTO
            {
                ID = exchange.ID,
                OldTicketID = exchange.OldTicket.TicketId,

                NewTicketID = exchange.NewTicket == null
                    ? null
                    : exchange.NewTicket.TicketId,

                NewBookingID = exchange.NewBooking == null
                    ? null
                    : exchange.NewBooking.BookingID,

                PriceDifference = exchange.PriceDifference,
                Status = exchange.Status
            };
        }

        private static Exchange ToDomain(
            ExchangeDTO dto,
            Ticket oldTicket,
            Ticket? newTicket,
            Book? newBooking,
            ExchangePolicy policy)
        {
            return new Exchange(
                dto.ID,
                oldTicket,
                newTicket,
                newBooking,
                policy,
                dto.PriceDifference,
                dto.Status);
        }


        // ==========================================
        // PRICING SERVICE
        // ==========================================

        private static PricingServiceDTO ToDTO(
            PricingService pricingService)
        {
            return new PricingServiceDTO
            {
                MorningPrice = pricingService.MorningPrice,
                EveningPrice = pricingService.EveningPrice,
                GoldExtra = pricingService.GoldExtra
            };
        }

        private static PricingService ToDomain(
            PricingServiceDTO dto)
        {
            return new PricingService(
                dto.MorningPrice,
                dto.EveningPrice,
                dto.GoldExtra);
        }


        // ==========================================
        // REFUND POLICY
        // ==========================================

        private static RefundPolicyDTO ToDTO(RefundPolicy policy)
        {
            return new RefundPolicyDTO
            {
                IsEnabled = policy.IsEnabled
            };
        }

        private static RefundPolicy ToDomain(
            RefundPolicyDTO dto)
        {
            return new RefundPolicy(dto.IsEnabled);
        }


        // ==========================================
        // EXCHANGE POLICY
        // ==========================================

        private static ExchangePolicyDTO ToDTO(
            ExchangePolicy policy)
        {
            return new ExchangePolicyDTO
            {
                IsEnabled = policy.IsEnabled
            };
        }

        private static ExchangePolicy ToDomain(
            ExchangePolicyDTO dto)
        {
            return new ExchangePolicy(dto.IsEnabled);
        }
    }
}
