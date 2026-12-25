using System;
using Cinema_Seat_Booking.Persistence;
namespace Cinema_Seat_Booking.Modules
{
    internal enum RefundStatus
    {
        Pending,
        Approved,
        Rejected
    }

    internal class Refund
    {
        public int ID { get; private set; }
        public Ticket Ticket { get; private set; }
        public decimal Amount { get; private set; }
        public RefundStatus Status { get; private set; }

        private RefundPolicy RefundPolicy { get; set; }

        // New Refund
        internal Refund(
            int id,
            Ticket ticket,
            RefundPolicy refundPolicy)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Ticket = ticket ??
                throw new ArgumentNullException(nameof(ticket));

            RefundPolicy = refundPolicy ??
                throw new ArgumentNullException(nameof(refundPolicy));

            if (ticket.Status != TicketStatus.Active)
                throw new InvalidOperationException(
                    "Only active tickets can be refunded.");

            ID = id;
            Amount = 0;
            Status = RefundStatus.Pending;
        }

        // Restore Refund from JSON
        internal Refund(
            int id,
            Ticket ticket,
            RefundPolicy refundPolicy,
            decimal amount,
            RefundStatus status)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Ticket = ticket ??
                throw new ArgumentNullException(nameof(ticket));

            RefundPolicy = refundPolicy ??
                throw new ArgumentNullException(nameof(refundPolicy));

            if (amount < 0 || amount > ticket.PurchasePrice)
                throw new ArgumentException("Invalid refund amount.");

            if (!Enum.IsDefined(typeof(RefundStatus), status))
                throw new ArgumentException("Invalid refund status.");

            ID = id;
            Amount = amount;
            Status = status;
        }

        public decimal CalculateRefund(TimeSpan remainingTime)
        {
            if (!RefundPolicy.IsEnabled)
                throw new InvalidOperationException(
                    "Refund policy is disabled.");

            decimal percentage =
                RefundPolicy.GetRefundPercentage(remainingTime);

            return Ticket.PurchasePrice * percentage / 100m;
        }

        public void ProcessRefund(
            DateTime showTime,
            DateTime refundRequestTime)
        {
            if (Status != RefundStatus.Pending)
                throw new InvalidOperationException(
                    "This refund request has already been processed.");

            if (!RefundPolicy.IsEnabled)
            {
                Status = RefundStatus.Rejected;
                return;
            }

            if (showTime == DateTime.MinValue ||
                refundRequestTime == DateTime.MinValue)
            {
                throw new ArgumentException("Invalid date or time.");
            }

            // Check ticket status again before processing
            if (Ticket.Status != TicketStatus.Active)
            {
                Status = RefundStatus.Rejected;
                return;
            }

            TimeSpan remainingTime = showTime - refundRequestTime;

            if (remainingTime <= TimeSpan.Zero)
            {
                Status = RefundStatus.Rejected;
                return;
            }

            decimal refundAmount = CalculateRefund(remainingTime);

            if (refundAmount <= 0)
            {
                Status = RefundStatus.Rejected;
                return;
            }

            // Do not refund more than the ticket purchase price
            Amount = Math.Min(refundAmount, Ticket.PurchasePrice);

            // Cancel ticket only after successful refund approval
            Ticket.CancelTicket();

            Status = RefundStatus.Approved;
        }

        public override string ToString()
        {
            return $"Refund ID: {ID}, " +
                   $"Ticket ID: {Ticket.TicketId}, " +
                   $"Amount: {Amount}, " +
                   $"Status: {Status}";
        }
    }
}
