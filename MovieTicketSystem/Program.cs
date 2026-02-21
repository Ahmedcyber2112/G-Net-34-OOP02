using System;

namespace MovieTicketSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            Console.WriteLine("=== Movie Ticket Booking System ===\n");

            // a) Enter data for 3 tickets
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"--- Enter details for Ticket {i + 1} ---");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row: ");
                int row = int.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int seatNum = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                SeatLocation seat = new SeatLocation(row, seatNum);
                Ticket t = new Ticket(movieName, type, seat, price);
                cinema.AddTicket(t);

                Console.WriteLine();
            }

            // b) Print tickets at index 0, 1, 2
            Console.WriteLine("=== All Tickets ===");
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];
                if (t != null)
                    Console.WriteLine(t);
            }

            // c) Search by movie name
            Console.Write("\nEnter movie name to search: ");
            string searchName = Console.ReadLine();
            Ticket found = cinema.GetTicketByMovieName(searchName);
            if (found != null)
                Console.WriteLine("Found: " + found);
            else
                Console.WriteLine("Not Found");

            // d) Total tickets sold
            Console.WriteLine($"\nTotal Tickets Sold: {cinema.TotalTicketsSold()}");

            // e) Generate 2 booking references
            Console.WriteLine("\n=== Booking References ===");
            Console.WriteLine(BookingHelper.GenerateBookingReference());
            Console.WriteLine(BookingHelper.GenerateBookingReference());

            // f) Group discount for 5 tickets at 80 EGP
            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"\nGroup Discount for 5 tickets at 80 EGP: {groupTotal} EGP");
        }
    }
}