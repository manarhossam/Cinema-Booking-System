using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.DTOs;
using Cinema_Seat_Booking.Modules;
using Cinema_Seat_Booking.Persistence;
using Cinema_Seat_Booking.SEAT;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Seat_Booking.Services
{
    internal class ReportService
    {
        private readonly DataManager dataManager;

        public ReportService(DataManager dataManager)
        {
            this.dataManager = dataManager
                ?? throw new ArgumentNullException(nameof(dataManager));
        }


        // ==========================================
        // 1. SHOW OCCUPANCY REPORT
        // ==========================================

        public List<ShowOccupancyDTO> GetShowOccupancyReport()
        {
            List<ShowOccupancyDTO> report = new();

            foreach (Showtime showtime in dataManager.Data.Showtimes)
            {
                int totalSeats = showtime.ShowSeats.Count;

                int bookedSeats = showtime.ShowSeats.Count(
                    s => s.Status == SeatStatus.Booked);

                double occupancyPercentage = totalSeats == 0
                    ? 0
                    : (double)bookedSeats / totalSeats * 100;

                Movie movie = dataManager.GetMovie(showtime.MovieId) ?? throw new InvalidDataException("Missing movie.");
                Hall hall = dataManager.GetHall(showtime.HallId) ?? throw new InvalidDataException("Missing hall.");

                report.Add(new ShowOccupancyDTO
                {
                    ShowtimeId = showtime.Id,
                    MovieTitle = movie.Title,
                    HallName = hall.Name,

                    TotalSeats = totalSeats,
                    BookedSeats = bookedSeats,

                    OccupancyPercentage = Math.Round(
                        occupancyPercentage, 2)
                });
            }

            return report;
        }


        // ==========================================
        // 2. BEST-SELLING MOVIES REPORT
        // ==========================================

        public List<BestSellingMovieDTO> GetBestSellingMovies()
        {
            List<BestSellingMovieDTO> report = new();

            foreach (Movie movie in dataManager.Data.Movies)
            {
                int ticketsSold = dataManager.Data.Books

                    // Only confirmed bookings
                    .Where(b => b.Status == Booking_Status.Confirmed)

                    // Get all tickets from those bookings
                    .SelectMany(b => b.Tickets)

                    // Count active tickets for this movie
                    .Count(t =>
                        t.Showtime.MovieId == movie.Id &&
                        t.Status == TicketStatus.Active);

                report.Add(new BestSellingMovieDTO
                {
                    MovieId = movie.Id,
                    MovieTitle = movie.Title,
                    TicketsSold = ticketsSold
                });
            }

            return report
                .OrderByDescending(m => m.TicketsSold)
                .ToList();
        }


        // ==========================================
        // 3. HALL INCOME REPORT
        // ==========================================

        public List<HallIncomeDTO> GetHallIncomeReport()
        {
            List<HallIncomeDTO> report = new();

            // Get bookings that have successful payments.
            foreach (Hall hall in dataManager.Data.Halls)
            {
                var payments = dataManager.Data.Payments
                    .Where(p => p.IsPaid && p.Booking.Showtime.HallId == hall.Id)
                    .ToList();
                decimal grossIncome = payments.Sum(p => p.Amount);
                decimal totalRefunds = payments.Sum(p => p.RefundedAmount);
                decimal netIncome = grossIncome - totalRefunds;


                report.Add(new HallIncomeDTO
                {
                    HallId = hall.Id,
                    HallName = hall.Name,

                    GrossIncome = grossIncome,
                    TotalRefunds = totalRefunds,
                    NetIncome = netIncome
                });
            }

            return report;
        }
    }
}
