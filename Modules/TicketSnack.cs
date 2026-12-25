using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema_Seat_Booking.Modules
{
    internal class TicketSnack
    {
        private readonly List<TicketSnackItem> snacks = new();

        public Ticket Ticket { get; private set; }

        public decimal TotalPrice { get; private set; }

        public IReadOnlyList<TicketSnackItem> Items =>
            snacks.AsReadOnly();

        public TicketSnack(Ticket ticket)
        {
            Ticket = ticket
                ?? throw new ArgumentNullException(nameof(ticket));

            TotalPrice = 0;
        }

        public void AddSnack(SnackCombo snack)
        {
            if (snack == null)
                throw new ArgumentNullException(nameof(snack));

            if (snack.Availability != SnackCombo_Availability.Available)
                throw new InvalidOperationException(
                    "Sorry, this snack is unavailable.");

            if (snacks.Count >= 2)
                throw new InvalidOperationException(
                    "You can only add 2 snacks per ticket.");

            if (snacks.Any(x => x.Snack.ComboID == snack.ComboID))
                throw new InvalidOperationException(
                    "This snack has already been added.");

            TicketSnackItem item = new TicketSnackItem(snack);

            snacks.Add(item);
            TotalPrice += item.PurchasePrice;
        }

        public void RefundSnack(SnackCombo snack)
        {
            if (snack == null)
                throw new ArgumentNullException(nameof(snack));

            TicketSnackItem? item = snacks.FirstOrDefault(
                x => x.Snack.ComboID == snack.ComboID);

            if (item == null)
                throw new InvalidOperationException(
                    "This snack was not added to the ticket.");

            snacks.Remove(item);
            TotalPrice -= item.PurchasePrice;
        }

        public void ExchangeSnack(
            SnackCombo oldSnack,
            SnackCombo newSnack)
        {
            if (oldSnack == null)
                throw new ArgumentNullException(nameof(oldSnack));

            if (newSnack == null)
                throw new ArgumentNullException(nameof(newSnack));

            TicketSnackItem? oldItem = snacks.FirstOrDefault(
                x => x.Snack.ComboID == oldSnack.ComboID);

            if (oldItem == null)
                throw new InvalidOperationException(
                    "This snack was not added to the ticket.");

            if (newSnack.Availability != SnackCombo_Availability.Available)
                throw new InvalidOperationException(
                    "Sorry, this snack is unavailable.");

            if (snacks.Any(x =>
                x.Snack.ComboID == newSnack.ComboID))
                throw new InvalidOperationException(
                    "This snack is already in the ticket.");

            int index = snacks.IndexOf(oldItem);

            TicketSnackItem newItem = new TicketSnackItem(newSnack);

            snacks[index] = newItem;

            TotalPrice = TotalPrice
                - oldItem.PurchasePrice
                + newItem.PurchasePrice;
        }

        // Used by CinemaDataMapper only
        internal void RestoreItem(
            SnackCombo snack,
            decimal purchasePrice)

        {
            if (snack == null)
                throw new ArgumentNullException(nameof(snack));

            if (purchasePrice <= 0)
                throw new ArgumentException("Invalid purchase price.");

            if (snacks.Count >= 2)
                throw new InvalidOperationException(
                    "A ticket cannot have more than 2 snacks.");

            if (snacks.Any(x => x.Snack.ComboID == snack.ComboID))
                throw new InvalidOperationException(
                    "Duplicate snack item.");

            TicketSnackItem item =
                new TicketSnackItem(snack, purchasePrice);

            snacks.Add(item);
            TotalPrice += item.PurchasePrice;
        }
    }
}
