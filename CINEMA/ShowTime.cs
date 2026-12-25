using Cinema_Seat_Booking.SEAT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Cinema_Seat_Booking.DTOs;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{
    internal enum ShowPeriod
    {
        Morning,
        Evening
    }

    internal class Showtime
    {
        private static int nextId = 201;

        private readonly List<ShowSeat> showSeats = new();

        public int Id { get; }
        public int MovieId { get; }
        public int HallId { get; }
        public DateTime StartTime { get; }
        public ShowPeriod Period { get; }

        public IReadOnlyList<ShowSeat> ShowSeats =>
            showSeats.AsReadOnly();

        public Showtime(
            int movieId,
            int hallId,
            DateTime startTime,
            ShowPeriod period)
        {
            if (movieId <= 0)
                throw new ArgumentException("Please enter a valid movie ID.");

            if (hallId <= 0)
                throw new ArgumentException("Please enter a valid hall ID.");

            if (startTime <= DateTime.Now)
                throw new ArgumentException("Please choose a future showtime.");

            if (!Enum.IsDefined(typeof(ShowPeriod), period))
                throw new ArgumentException("Invalid show period.");

            ShowPeriod expectedPeriod = startTime.Hour < 12
                ? ShowPeriod.Morning
                : ShowPeriod.Evening;

            if (period != expectedPeriod)
                throw new ArgumentException(
                    "Show period does not match the showtime.");

            MovieId = movieId;
            HallId = hallId;
            StartTime = startTime;
            Period = period;

            Id = nextId++;
        }
        internal Showtime(
            int id,
            int movieId,
            int hallId,
            DateTime startTime,
            ShowPeriod period)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Showtime ID.");

            if (movieId <= 0 || hallId <= 0)
                throw new ArgumentException("Invalid Movie or Hall ID.");

            if (startTime == DateTime.MinValue)
                throw new ArgumentException("Invalid start time.");

            if (!Enum.IsDefined(typeof(ShowPeriod), period))
                throw new ArgumentException("Invalid show period.");

            ShowPeriod expectedPeriod = startTime.Hour < 12
                ? ShowPeriod.Morning
                : ShowPeriod.Evening;

            if (period != expectedPeriod)
                throw new ArgumentException(
                    "Show period does not match the showtime.");

            Id = id;
            MovieId = movieId;
            HallId = hallId;
            StartTime = startTime;
            Period = period;

            if (id >= nextId)
                nextId = id + 1;
        }
        public void CreateShowSeats(Hall hall)
        {
            if (hall == null)
                throw new ArgumentNullException(nameof(hall));

            if (hall.Id != HallId)
                throw new ArgumentException(
                    "This hall does not belong to this showtime.");

            if (showSeats.Count > 0)
                throw new InvalidOperationException(
                    "Show seats have already been created.");

            if (hall.Seats.Count == 0)
                throw new InvalidOperationException(
                    "This hall has no seats.");

            foreach (Seat seat in hall.Seats)
            {
                if (seat.Hall.Id != hall.Id)
                    throw new InvalidOperationException(
                        "Invalid seat in hall.");

                showSeats.Add(new ShowSeat(seat, this));
            }
        }

        public List<Seat> GetAvailableSeats()
        {
            List<Seat> availableSeats = new();

            foreach (ShowSeat showSeat in showSeats)
            {
                if (showSeat.Status == SeatStatus.Available)
                    availableSeats.Add(showSeat.Seat);
            }

            return availableSeats;
        }
        internal void RestoreShowSeats(
    Hall hall,
    List<ShowSeatDTO> showSeatDTOs)
        {
            if (hall == null)
                throw new ArgumentNullException(nameof(hall));

            if (showSeatDTOs == null)
                throw new ArgumentNullException(nameof(showSeatDTOs));

            if (hall.Id != HallId)
                throw new ArgumentException("Hall does not match showtime.");

            if (showSeats.Count > 0)
                throw new InvalidOperationException("Show seats already exist.");

            if (showSeatDTOs.Count != hall.Seats.Count)
                throw new InvalidDataException("Invalid show seat count.");

            foreach (var seat in hall.Seats)
            {
                var seatDTO = showSeatDTOs.SingleOrDefault(
                    x => x.SeatId == seat.SeatId);

                if (seatDTO == null)
                    throw new InvalidDataException(
                        $"Seat {seat.SeatId} was not found.");

                showSeats.Add(new ShowSeat(
                    seat,
                    this,
                    seatDTO.Status
                ));
            }
        }
    }
}
