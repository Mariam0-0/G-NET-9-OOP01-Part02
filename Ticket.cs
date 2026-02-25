using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_OOP01_Part02
{
    internal class Ticket
    {
        #region Requirments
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
        #endregion


        public string MovieName;
        public TicketType Type;
        public SeatLocation Seat;
        private double Price;

        public Ticket(string movieName) : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50)
        {
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public double CalcTotal(double taxPercent)
        {
            return Price + taxPercent*Price;
        }
        public void ApplyDiscount(ref double discountAmount)
        {
            if(discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
            else
            {
                Console.WriteLine("Invalid Discount");
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("\n===== Ticket Info =====");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type    : {Type}");
            Console.WriteLine($"Seat    : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(0.14):F2}");
        }

        public void PrintAfterDiscount(double discountBefore)
        {
            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine($"Discount Before : {discountBefore:F2}");
            Console.WriteLine($"Discount After   : 0.00");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type    : {Type}");
            Console.WriteLine($"Seat    : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total (14% tax) : {CalcTotal(0.14):F2}");
        }
    }
}
