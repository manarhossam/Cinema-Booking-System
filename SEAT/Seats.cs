using Cinema_Seat_Booking.CINEMA;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace Cinema_Seat_Booking.SEAT
{


    internal enum SeatType
    {
        Standard,
        VIP,
        Wheelchair,
        Couple
    }

    internal class Seat
    {
        public string SeatId { get; }
        public string Row { get; }
        public int SeatNum { get; }
        public SeatDirection Direction { get; }
        public Hall Hall { get; }
        public SeatType Type { get; }
        public bool IsWheelchair { get; }
        public int? PairId { get; }

        public Seat(
            Hall hall,
            string row,
            int seatNum,
            SeatDirection direction,
            SeatType type,
            int? pairId = null)
        {
            if (hall == null)
                throw new ArgumentNullException(nameof(hall));

            if (string.IsNullOrWhiteSpace(row))
                throw new ArgumentException("Invalid row.");

            if (seatNum <= 0)
                throw new ArgumentException("Seat number must be positive.");

            if (!Enum.IsDefined(typeof(SeatType), type))
                throw new ArgumentException("Invalid seat type.");

            if (hall.Type == HallType.VIP)
            {
                if (direction != SeatDirection.None)
                    throw new ArgumentException("VIP seats must have None direction.");

                if (row.Length != 1 || row[0] < 'A' || row[0] > 'J')
                    throw new ArgumentException("Invalid VIP row.");

                if (seatNum > 10)
                    throw new ArgumentException("VIP seats must be between 1 and 10.");

                if (row == "J")
                {
                    if (type != SeatType.Couple)
                        throw new ArgumentException("Last VIP row must contain Couple seats.");
                }
                else if (seatNum == 1 || seatNum == 10)
                {
                    if (type != SeatType.Wheelchair)
                        throw new ArgumentException("Invalid wheelchair seat position.");
                }
                else if (type != SeatType.VIP)
                {
                    throw new ArgumentException("Invalid VIP seat type.");
                }
            }
            else
            {
                if (!Enum.IsDefined(typeof(SeatDirection), direction) ||
                    direction == SeatDirection.None)
                    throw new ArgumentException("Invalid seat direction.");

                if (row.Length != 1 || row[0] < 'A' || row[0] > 'F')
                    throw new ArgumentException("Invalid Standard row.");

                if (seatNum > 6)
                    throw new ArgumentException("Standard seats must be between 1 and 6.");

                if (type == SeatType.Wheelchair)
                {
                    if (seatNum != 1 && seatNum != 6)
                        throw new ArgumentException("Invalid wheelchair seat position.");
                }
                else if (type != SeatType.Standard)
                {
                    throw new ArgumentException("Invalid Standard seat type.");
                }
            }

            if (type == SeatType.Couple)
            {
                if (pairId == null || pairId < 1 || pairId > 5)
                    throw new ArgumentException("Invalid couple Pair ID.");
            }
            else if (pairId != null)
            {
                throw new ArgumentException("Only couple seats can have a Pair ID.");
            }

            Hall = hall;
            Row = row;
            SeatNum = seatNum;
            Direction = direction;
            Type = type;
            IsWheelchair = type == SeatType.Wheelchair;
            PairId = pairId;

            SeatId = $"{hall.Id}-{Row}-{Direction}-{SeatNum}";
        }
    }


}
