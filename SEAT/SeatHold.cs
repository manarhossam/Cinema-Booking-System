using Cinema_Seat_Booking.Modules;
using System;

namespace Cinema_Seat_Booking.SEAT
{
    internal enum SeatHoldStatus
    {
        Active,
        Released,
        Expired,
        Confirmed
    }

    internal class SeatHold
    {
        private static readonly TimeSpan HoldDuration =
            TimeSpan.FromHours(2);

        public int Id { get; private set; }
        public ShowSeat ShowSeat { get; private set; }
        public Customer Customer { get; private set; }
        public DateTime HeldAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public SeatHoldStatus Status { get; private set; }

        public SeatHold(int id, ShowSeat showSeat,
                        Customer customer, DateTime heldAt)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            ShowSeat = showSeat ??
                throw new ArgumentNullException(nameof(showSeat));

            Customer = customer ??
                throw new ArgumentNullException(nameof(customer));

            if (heldAt == DateTime.MinValue)
                throw new ArgumentException("Invalid hold time.");

            if (showSeat.Status != SeatStatus.Held)
                throw new InvalidOperationException(
                    "The seat must be held before creating a SeatHold.");

            Id = id;
            HeldAt = heldAt;
            ExpiresAt = heldAt.Add(HoldDuration);
            Status = SeatHoldStatus.Active;
        }
        internal SeatHold(
            int id,
            ShowSeat showSeat,
            Customer customer,
            DateTime heldAt,
            DateTime expiresAt,
            SeatHoldStatus status)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid hold ID.");

            if (showSeat == null)
                throw new ArgumentNullException(nameof(showSeat));

            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (heldAt == DateTime.MinValue ||
                expiresAt <= heldAt)
                throw new ArgumentException("Invalid hold dates.");

            if (!Enum.IsDefined(typeof(SeatHoldStatus), status))
                throw new ArgumentException("Invalid hold status.");

            Id = id;
            ShowSeat = showSeat;
            Customer = customer;
            HeldAt = heldAt;
            ExpiresAt = expiresAt;
            Status = status;
        }

        public bool IsExpired(DateTime currentTime)
        {
            if (currentTime == DateTime.MinValue)
                throw new ArgumentException("Invalid current time.");

            return Status == SeatHoldStatus.Active &&
                   currentTime >= ExpiresAt;
        }

        public void Expire(DateTime currentTime)
        {
            if (!IsExpired(currentTime))
                throw new InvalidOperationException(
                    "This hold cannot expire yet.");

            ShowSeat.Release();
            Status = SeatHoldStatus.Expired;
        }

        public void Release()
        {
            if (Status != SeatHoldStatus.Active)
                throw new InvalidOperationException(
                    "Only active holds can be released.");

            ShowSeat.Release();
            Status = SeatHoldStatus.Released;
        }

        public void Confirm() => Confirm(DateTime.Now);

        public void Confirm(DateTime now)
        {
            if (now < HeldAt || now >= ShowSeat.Showtime.StartTime || IsExpired(now))
                throw new InvalidOperationException("Hold is outside its confirmation window.");
            if (Status != SeatHoldStatus.Active)
                throw new InvalidOperationException(
                    "Only active holds can be confirmed.");

            ShowSeat.Book();
            Status = SeatHoldStatus.Confirmed;
        }
    }
}
