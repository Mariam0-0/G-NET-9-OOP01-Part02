using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Threading;
using System;

namespace G_NET_9_OOP01_Part02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART 02
            //Movie Ticket Booking System

            //User Story: You're building a simple Movie Ticket Booking System for a cinema. The system manages ticket types, seat locations, pricing, and payments. Build it as a Console Application that reads data from the user and prints the booking summary.

            //what you need to build:
            //            Each ticket has a type that can only be one of: Standard, VIP, or IMAX. How would you represent this ?
            //            You need a type to represent a seat location(Row as a char like 'A', 'B', and Number as an int).Should this be a class or a struct? Create it.
            //Create a Ticket class with :
            //            MovieName(public), 
            //            Type(public)
            //            Seat(public)
            //            Price(private). 
            //Sometimes a ticket is created with all info, sometimes with just the movie   name(default type Standard, seat A1, price 50). Handle both without repeating initialization logic.
            //        Add three methods to the Ticket class:
            //        CalcTotal() — receives a taxPercent (double), calculates the total after tax and returns it.The original price must stay unchanged.
            //ApplyDiscount() — receives a discountAmount (double) . If discount is valid (> 0 and ≤ Price), deducts it from Price and sets discountAmount to 0 (consumed). Otherwise, the discount stays unchanged.
            //PrintTicket() — prints the full ticket info.

            // ========================================================================================================

            #endregion
            #region Main

            string name;
            TicketType type;
            char seatRow;
            int seatNum;
            double price, discount;
            Console.Write("Enter movie name: ");
            name = Console.ReadLine();

            Console.Write("Enter ticket type (0 = Standard, 1 = VIP, 2 = IMAX): ");
            Enum.TryParse(Console.ReadLine(), out type);

            Console.Write("Enter seat row (A, B, C, ...): ");
            seatRow = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Console.Write("Enter seat number: ");
            int.TryParse(Console.ReadLine(), out seatNum);

            Console.Write("Enter Price: ");
            double.TryParse(Console.ReadLine(), out price);

            Console.Write("Enter discount amount: ");
            double.TryParse(Console.ReadLine(), out discount);



            SeatLocation seat = new SeatLocation(seatRow, seatNum);
            Ticket ticket = new Ticket(name,type,seat, price);

            double originalDiscount = discount; 
            ticket.PrintTicket();
            ticket.ApplyDiscount(ref discount);
            ticket.PrintAfterDiscount(originalDiscount);






            #endregion
        }
    }
}
