using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public class Ticket
    {
        // Static field
        private static int ticketCounter = 0;

        // Private fields
        private string movieName;
        private TicketType type;
        private SeatLocation seat;
        private double price;

        // Static Property
        public int TicketId { get; private set; }

        // Properties with validation
        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    movieName = value;
            }
        }

        public TicketType Type
        {
            get { return type; }
            set { type = value; }
        }

        public SeatLocation Seat
        {
            get { return seat; }
            set { seat = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        // Calculated property (not stored)
        public double PriceAfterTax
        {
            get { return price * 1.14; }
        }

        // Constructor
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        // Static method
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public override string ToString()
        {
            return $"Ticket ID: {TicketId} | Movie: {MovieName} | " +
                   $"Type: {Type} | Seat: {Seat} | " +
                   $"Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
        }
    }
}
