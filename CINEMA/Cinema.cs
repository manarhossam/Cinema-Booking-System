using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema_Seat_Booking.CINEMA
{
    internal class Cinema
    {
        public string Name { get; }
        public List<Hall> Halls { get; }
        public List<Movie> Movies { get; }
        public List<Showtime> Showtimes { get; }

        public Cinema(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Please enter a valid cinema name.");

            Name = name;

            Halls = new List<Hall>();
            Movies = new List<Movie>();
            Showtimes = new List<Showtime>();
        }
    }
}
