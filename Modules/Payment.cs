using Cinema_Seat_Booking.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.Modules
{
    internal class Payment: IRefundable

    {
        private int paymentId;
        private Booking booking;
        private decimal amount;
        private bool isPaid;
        private bool isRefunded;

        public Payment(int id, Booking booking, decimal amount)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Payment ID.");

            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            paymentId = id;
            this.booking = booking;
            this.amount = amount;
            isPaid = false;
            isRefunded = false;
        }

        public void Pay()
        {
            if (isPaid)
                throw new InvalidOperationException("Payment already completed.");

            isPaid = true;
        }

      
        

        public override string ToString()
        {
            return $"Payment ID: {paymentId}\n" +
                   $"Booking: {booking}\n" +
                   $"Amount: {amount}\n" +
                   $"Paid: {isPaid}\n" +
                   $"Refunded: {isRefunded}";
        }
        public void Refund()
        {
            if (!isPaid)
                throw new InvalidOperationException("Payment is not completed.");

            if (isRefunded)
                throw new InvalidOperationException("Payment already refunded.");

            isRefunded = true;

            Console.WriteLine("Payment Refunded Successfully");
        }
    }

}
