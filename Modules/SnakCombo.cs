using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class SnackCombo
    {

        private int comboId;
        private string name;
        private decimal price;

        public SnackCombo(int id, string name, decimal price)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Combo ID.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Combo name is required.");

            if (price <= 0)
                throw new ArgumentException("Price must be positive.");

            comboId = id;
            this.name = name;
            this.price = price;
        }

   
        public decimal GetPrice()
        {
            return price;
        }

        public override string ToString()
        {
            return $"Combo ID: {comboId}\n" +
                   $"Name: {name}\n" +
                   $"Price: {price}";
        }
    }
}
