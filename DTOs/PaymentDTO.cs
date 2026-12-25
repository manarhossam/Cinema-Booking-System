namespace Cinema_Seat_Booking.DTOs
{
    internal class PaymentDTO
    {
        public int PaymentId { get; set; }
        public int BookingID { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
        public bool IsRefunded { get; set; }
        public decimal RefundedAmount { get; set; }
    }
}
