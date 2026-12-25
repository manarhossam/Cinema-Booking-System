using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{
    internal class MovieDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int Duration { get; set; }
        public required string Description { get; set; }
        public int TimesShown { get; set; }
    }
}
