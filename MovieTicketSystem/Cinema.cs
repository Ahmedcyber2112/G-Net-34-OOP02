using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        // Indexer
        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= tickets.Length)
                    return null;
                return tickets[index];
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        // Get ticket by movie name
        public Ticket GetTicketByMovieName(string movieName)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null && ticket.MovieName == movieName)
                    return ticket;
            }
            return null;
        }

        // Add ticket to first available slot
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false; // Cinema is full
        }

        // Total tickets sold
        public int TotalTicketsSold()
        {
            int count = 0;
            foreach (var ticket in tickets)
                if (ticket != null) count++;
            return count;
        }
    }
}
