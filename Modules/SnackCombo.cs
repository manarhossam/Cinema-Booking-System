using System;
using Cinema_Seat_Booking.Persistence;
namespace Cinema_Seat_Booking.Modules
{
    internal enum SnackCombo_Availability
    {
        Available,
        Unavailable
    }

    internal class SnackCombo
    {
        public int ComboID { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public SnackCombo_Availability Availability { get; private set; }

        public SnackCombo(
            int id,
            string name,
            decimal price,
            SnackCombo_Availability availability)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Combo name is required.");

            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price));

            if (!Enum.IsDefined(typeof(SnackCombo_Availability), availability))
                throw new ArgumentException("Invalid availability value.");

            ComboID = id;
            Name = name;
            Price = price;
            Availability = availability;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(newPrice));

            Price = newPrice;
        }

        public void UpdateAvailability(SnackCombo_Availability availability)
        {
            if (!Enum.IsDefined(typeof(SnackCombo_Availability), availability))
                throw new ArgumentException("Invalid availability value.");

            Availability = availability;
        }

        public override string ToString()
        {
            return $"Combo ID: {ComboID}\n" +
                   $"Name: {Name}\n" +
                   $"Price: {Price}\n" +
                   $"Availability: {Availability}";
        }
    }
}
