using System;

using Cinema_Seat_Booking.Persistence;
namespace Cinema_Seat_Booking.Modules
{
    internal class Payment 
    {
        public int PaymentId { get; private set; }
        public Book Booking { get; private set; }
        public decimal Amount { get; private set; }

        public bool IsPaid { get; private set; }

        public bool IsRefunded { get; private set; }

        public decimal RefundedAmount { get; private set; }

        public decimal RemainingAmount => Amount - RefundedAmount;

        public Payment(int id, Book booking, decimal amount)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Booking = booking ??
                throw new ArgumentNullException(nameof(booking));

            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            PaymentId = id;
            Amount = amount;
            IsPaid = false;
            IsRefunded = false;
            RefundedAmount = 0;
        }
        internal Payment(
            int id,
            Book booking,
            decimal amount,
            bool isPaid,
            bool isRefunded,
            decimal refundedAmount)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid payment ID.");

            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            if (amount <= 0 || refundedAmount < 0 || refundedAmount > amount)
                throw new ArgumentException("Invalid payment amounts.");

            if (refundedAmount > 0 && !isPaid)
                throw new ArgumentException("An unpaid payment cannot have a refunded amount.");

            if (isRefunded != (refundedAmount == amount && amount > 0))
                throw new ArgumentException("Invalid refund state.");

            PaymentId = id;
            Booking = booking;
            Amount = amount;
            IsPaid = isPaid;
            IsRefunded = isRefunded;
            RefundedAmount = refundedAmount;
        }

        public void Pay()
        {
            if (IsPaid)
                throw new InvalidOperationException(
                    "Payment already completed.");

            IsPaid = true;
        }

        public void Refund(decimal amount)
        {
            if (!IsPaid)
                throw new InvalidOperationException(
                    "Payment is not completed.");

            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (amount > RemainingAmount)
                throw new InvalidOperationException(
                    "Refund amount exceeds the remaining amount.");

            RefundedAmount += amount;

            IsRefunded = RemainingAmount == 0;
        }

        public override string ToString()
        {
            return $"Payment ID: {PaymentId}\n" +
                   $"Booking ID: {Booking.BookingID}\n" +
                   $"Amount: {Amount}\n" +
                   $"Paid: {IsPaid}\n" +
                   $"Refunded Amount: {RefundedAmount}\n" +
                   $"Remaining Amount: {RemainingAmount}\n" +
                   $"Fully Refunded: {IsRefunded}";
        }
    }
}
