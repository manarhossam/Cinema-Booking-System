using System;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Modules
{
    internal class Customer
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;

        public Customer(int id, string name, string phoneNumber)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid customer ID.");

            Id = id;

            UpdateInfo(name, phoneNumber);
        }

        public void UpdateInfo(string name, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Please enter a valid customer name.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Please enter a valid phone number.");

            Name = name.Trim();
            PhoneNumber = phoneNumber.Trim();
        }

        public override string ToString()
        {
            return $"Customer ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Phone Number: {PhoneNumber}";
        }
    }
}
