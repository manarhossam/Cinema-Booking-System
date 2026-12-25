using Cinema_Seat_Booking.CINEMA;
using System;

namespace Cinema_Seat_Booking.SEAT
{
    internal enum SeatStatus
    {
        Available,
        Held,
        Booked
    }

    internal class ShowSeat
    {
        public Seat Seat { get; }
        public Showtime Showtime { get; }
        public SeatStatus Status { get; private set; }

        public ShowSeat(Seat seat, Showtime showtime)
        {
            Seat = seat ?? throw new ArgumentNullException(nameof(seat));
            Showtime = showtime ?? throw new ArgumentNullException(nameof(showtime));

            Status = SeatStatus.Available;
        }

        public void Hold()
        {
            if (Status != SeatStatus.Available)
                throw new InvalidOperationException("Seat is not available.");

            Status = SeatStatus.Held;
        }

        public void Book()
        {
            if (Status != SeatStatus.Held)
                throw new InvalidOperationException("Seat must be held before booking.");

            Status = SeatStatus.Booked;
        }

        public void Release()
        {
            if (Status != SeatStatus.Held)
                throw new InvalidOperationException("Only held seats can be released.");

            Status = SeatStatus.Available;
        }

        public void CancelBooking()
        {
            if (Status != SeatStatus.Booked)
                throw new InvalidOperationException("Only booked seats can be cancelled.");

            Status = SeatStatus.Available;
        }
        internal ShowSeat(Seat seat, Showtime showtime, SeatStatus status)
        {
            if (seat == null)
                throw new ArgumentNullException(nameof(seat));

            if (showtime == null)
                throw new ArgumentNullException(nameof(showtime));

            if (!Enum.IsDefined(typeof(SeatStatus), status))
                throw new ArgumentException("Invalid seat status.");

            Seat = seat;
            Showtime = showtime;
            Status = status;
        }
    }
}
