using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public struct SeatLocation
    {
        public int Row;
        public int SeatNumber;

        public SeatLocation(int row, int seatNumber)
        {
            Row = row;
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"Row {Row}, Seat {SeatNumber}";
        }
    }
}
