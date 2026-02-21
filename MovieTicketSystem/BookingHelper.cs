using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public static class BookingHelper
    {
        private static int refCounter = 0;

        // 10% discount if 5+ tickets
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
                return total * 0.90;
            return total;
        }

        // Generate unique booking reference like BK 1, BK 2, ...
        public static string GenerateBookingReference()
        {
            refCounter++;
            return $"BK {refCounter}";
        }
    }
}
