using System;
using System.Collections.Generic;
using System.Text;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{
    internal class Movie
    {
        private static int nextId = 301;

        public int Id { get; }
        public string Title { get; private set; }
        public int Duration { get; private set; }
        public string Description { get; private set; }
        public int TimesShown { get; private set; }

        public Movie(string title, int duration, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Please enter the title of the movie.");

            if (duration <= 0)
                throw new ArgumentException("Please enter a valid movie duration.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Please enter the description of the movie.");

            Title = title;
            Duration = duration;
            Description = description;

            TimesShown = 0;

            Id = nextId++;
        }
        internal Movie(
            int id,
            string title,
            int duration,
            string description,
            int timesShown)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Movie ID.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Movie title is required.");

            if (duration <= 0)
                throw new ArgumentException("Duration must be greater than zero.");

            if (timesShown < 0)
                throw new ArgumentException("Invalid times shown.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Movie description is required.");

            Id = id;
            Title = title;
            Duration = duration;
            Description = description;
            TimesShown = timesShown;

            // Prevent generating an ID that already exists.
            if (id >= nextId)
                nextId = id + 1;
        }
        public void UpdateMovie(string title, int duration, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Please enter a valid movie title.");

            if (duration <= 0)
                throw new ArgumentException("Please enter a valid movie duration.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Please enter a valid movie description.");

            Title = title;
            Duration = duration;
            Description = description;
        }
        public static void SetNextId(int lastId)
        {
            nextId = lastId + 1;
        }

        public void IncrementTimesShown()
        {
            TimesShown++;
        }

        public override string ToString()
        {
            return $"Title: {Title}\n" +
                   $"Duration: {Duration} min\n" +
                   $"Description: {Description}\n" +
                   $"Times Shown: {TimesShown}";
        }
    }
}
