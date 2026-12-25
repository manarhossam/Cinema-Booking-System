using Cinema_Seat_Booking.Modules;
using System;
using System.Linq;

namespace Cinema_Seat_Booking.Services
{
    internal class RefundService
    {
        public Refund CreateAndProcessRefund(
            CinemaData data,
            int refundId,
            Ticket ticket,
            DateTime showTime,
            DateTime refundRequestTime)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (data.RefundPolicy == null)
                throw new InvalidOperationException(
                    "Refund policy is missing.");

            // Check unique Refund ID
            if (data.Refunds.Any(r => r.ID == refundId))
                throw new InvalidOperationException(
                    "Refund ID already exists.");

            // Check duplicate Refund
            bool existingRefund = data.Refunds.Any(r =>
                r.Ticket.TicketId == ticket.TicketId &&
                (r.Status == RefundStatus.Pending ||
                 r.Status == RefundStatus.Approved));

            if (existingRefund)
                throw new InvalidOperationException(
                    "A pending or approved refund already exists for this ticket.");

            // Find Payment belonging to this Booking
            if (!data.Books.Contains(ticket.Book) || !ticket.Book.Tickets.Contains(ticket)
                || ticket.Book.Status != Booking_Status.Confirmed)
                throw new InvalidOperationException("Ticket must belong to a confirmed booking.");
            if (showTime != ticket.Showtime.StartTime)
                throw new ArgumentException("Incorrect show time.");

            Payment? payment = data.Payments.SingleOrDefault(p => p.Booking == ticket.Book && p.IsPaid);

            if (payment == null)
                throw new InvalidOperationException(
                    "Payment for this booking was not found.");

            // Create Refund
            Refund refund = new Refund(
                refundId,
                ticket,
                data.RefundPolicy
            );

            // Calculate expected refund before processing
            TimeSpan remainingTime = showTime - refundRequestTime;

            decimal expectedAmount = 0;

            if (data.RefundPolicy.IsEnabled &&
                remainingTime > TimeSpan.Zero)
            {
                expectedAmount = refund.CalculateRefund(remainingTime);
            }

            // Validate Payment only if refund is expected
            if (expectedAmount > 0)
            {
                if (!payment.IsPaid)
                    throw new InvalidOperationException(
                        "Cannot refund an unpaid payment.");

                if (expectedAmount > payment.RemainingAmount)
                    throw new InvalidOperationException(
                        "Refund exceeds the remaining payment amount.");
            }

            // Process Refund
            refund.ProcessRefund(showTime, refundRequestTime);

            // Update Payment only if Refund was approved
            if (refund.Status == RefundStatus.Approved)
            {
                payment.Refund(refund.Amount);
            }

            // Save Refund record
            data.Refunds.Add(refund);

            return refund;
        }
    }
}
