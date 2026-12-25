using System;

namespace Cinema_Seat_Booking.Modules
{
    internal class TicketSnackItem
    {
        public SnackCombo Snack { get; private set; }
        public decimal PurchasePrice { get; private set; }

        public TicketSnackItem(SnackCombo snack)
        {
            if (snack == null)
                throw new ArgumentNullException(nameof(snack));

            Snack = snack;
            PurchasePrice = snack.Price;
        }

        // Used when restoring saved data
        internal TicketSnackItem(SnackCombo snack, decimal purchasePrice)
        {
            if (snack == null)
                throw new ArgumentNullException(nameof(snack));

            if (purchasePrice <= 0)
                throw new ArgumentOutOfRangeException(nameof(purchasePrice));

            Snack = snack;
            PurchasePrice = purchasePrice;
        }
    }
}
