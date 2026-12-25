using Cinema_Seat_Booking.SEAT;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.CINEMA
{

    internal enum HallType
    {
        VIP,
        Standard
    }

    internal enum SeatDirection
    {
        None,
        Left,
        Center,
        Right
    }

    internal class Hall
    {
        public int Id { get; }
        public string Name { get; }
        public HallType Type { get; }

        private readonly List<Seat> seats = new();
        public IReadOnlyList<Seat> Seats => seats.AsReadOnly();

        public Hall(int id, string name, HallType type)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid hall ID.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Please enter a valid hall name.");

            if (!Enum.IsDefined(typeof(HallType), type))
                throw new ArgumentException("Invalid hall type.");

            Id = id;
            Name = name;
            Type = type;

            CreateSeats();
        }

        private void CreateSeats()
        {
            if (Type == HallType.VIP)
                CreateVIPSeats();
            else
                CreateStandardSeats();
        }

        private void CreateVIPSeats()
        {
            for (char row = 'A'; row <= 'J'; row++)
            {
                for (int seatNum = 1; seatNum <= 10; seatNum++)
                {
                    SeatType seatType;
                    int? pairId = null;

                    if (row == 'J')
                    {
                        seatType = SeatType.Couple;
                        pairId = (seatNum + 1) / 2;
                    }
                    else if (seatNum == 1 || seatNum == 10)
                    {
                        seatType = SeatType.Wheelchair;
                    }
                    else
                    {
                        seatType = SeatType.VIP;
                    }

                    seats.Add(new Seat(
                        this,
                        row.ToString(),
                        seatNum,
                        SeatDirection.None,
                        seatType,
                        pairId
                    ));
                }
            }
        }

        private void CreateStandardSeats()
        {
            char[] rows = { 'A', 'B', 'C', 'D', 'E', 'F' };

            foreach (char row in rows)
            {
                foreach (SeatDirection direction in new[]
                {
                SeatDirection.Left,
                SeatDirection.Center,
                SeatDirection.Right
            })
                {
                    for (int seatNum = 1; seatNum <= 6; seatNum++)
                    {
                        SeatType seatType =
                            (seatNum == 1 || seatNum == 6)
                            ? SeatType.Wheelchair
                            : SeatType.Standard;

                        seats.Add(new Seat(
                            this,
                            row.ToString(),
                            seatNum,
                            direction,
                            seatType
                        ));
                    }
                }
            }
        }
    }

}
