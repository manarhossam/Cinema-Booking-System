using Cinema_Seat_Booking.CINEMA;
using Cinema_Seat_Booking.SEAT;
using System;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Services
{
    internal class PricingService
    {
        public decimal MorningPrice { get; private set; }
        public decimal EveningPrice { get; private set; }
        public decimal GoldExtra { get; private set; }

        public PricingService(
            decimal morningPrice,
            decimal eveningPrice,
            decimal goldExtra)
        {
            ValidatePrices(morningPrice, eveningPrice, goldExtra);

            MorningPrice = morningPrice;
            EveningPrice = eveningPrice;
            GoldExtra = goldExtra;
        }


        public decimal CalculatePrice(Seat seat, Showtime showtime)
        {
            if (seat == null)
                throw new ArgumentNullException(nameof(seat));

            if (showtime == null)
                throw new ArgumentNullException(nameof(showtime));

            decimal amount = showtime.Period == ShowPeriod.Morning
                ? MorningPrice
                : EveningPrice;

            if (seat.Type == SeatType.VIP)
                amount += GoldExtra;

            return amount;
        }

        public void UpdatePrices(
            decimal newMorningPrice,
            decimal newEveningPrice)
        {
            if (newMorningPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(newMorningPrice));

            if (newEveningPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(newEveningPrice));

            MorningPrice = newMorningPrice;
            EveningPrice = newEveningPrice;
        }

        public void UpdateGoldExtra(decimal newGoldExtra)
        {
            if (newGoldExtra < 0)
                throw new ArgumentOutOfRangeException(nameof(newGoldExtra));

            GoldExtra = newGoldExtra;
        }

        private void ValidatePrices(
            decimal morningPrice,
            decimal eveningPrice,
            decimal goldExtra)
        {
            if (morningPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(morningPrice));

            if (eveningPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(eveningPrice));

            if (goldExtra < 0)
                throw new ArgumentOutOfRangeException(nameof(goldExtra));
        }
    }
}
