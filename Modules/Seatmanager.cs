using Cinema_Seat_Booking.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class Seatmanager
    {
        private Dictionary<string, SeatStatus> seats;

        public Seatmanager(int totalSeats)
        {
            if (totalSeats <= 0)
                throw new ArgumentException("Invalid seats number.");

            seats = new Dictionary<string, SeatStatus>();

            for (int i = 1; i <= totalSeats; i++)
            {
                seats.Add($"A{i}", SeatStatus.Available);
            }
        }

        public bool CheckAvailability(int count)
        {
            if (count <= 0)
                throw new ArgumentException("Enter a positive number.");

            int available = 0;

            foreach (var seat in seats)
            {
                if (seat.Value == SeatStatus.Available)
                    available++;
            }

            return available >= count;
        }

        public void HoldSeats(List<string> selectedSeats)
        {
            foreach (string seat in selectedSeats)
            {
                if (!seats.ContainsKey(seat) ||
                    seats[seat] != SeatStatus.Available)
                {
                    throw new InvalidOperationException(
                        $"Seat {seat} is not available.");
                }
            }

            foreach (string seat in selectedSeats)
                seats[seat] = SeatStatus.Held;
        }

        public void ConfirmSeats(List<string> selectedSeats)
        {
            foreach (string seat in selectedSeats)
            {
                if (!seats.ContainsKey(seat) ||
                    seats[seat] != SeatStatus.Held)
                    throw new InvalidOperationException("Seat is not held.");
            }

            foreach (string seat in selectedSeats)
                seats[seat] = SeatStatus.Booked;
        }

        public void ReleaseSeats(List<string> selectedSeats)
        {
            foreach (string seat in selectedSeats)
            {
                if (!seats.ContainsKey(seat) ||
                    seats[seat] != SeatStatus.Held)
                    throw new InvalidOperationException("Seat cannot be released.");
            }

            foreach (string seat in selectedSeats)
                seats[seat] = SeatStatus.Available;
        }

        public override string ToString()
        {
            string result = "";

            foreach (var seat in seats)
                result += $"{seat.Key}: {seat.Value}\n";

            return result;
        }
    }
}
