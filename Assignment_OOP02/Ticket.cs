using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace Assignment_OOP02
{
    public class Ticket
    {
        private string movieName = string.Empty;
        private double price;
        private static int ticketCounter = 0; 

        public int TicketId { get; private set; } 

        public string MovieName 
        { 
            get => movieName; 
            set 
            { 
                if (!string.IsNullOrWhiteSpace(value)) movieName = value; 
            } 
        }

        public double Price 
        { 
            get => price; 
            set 
            { 
                if (value > 0) price = value; 
            } 
        }


        public double PriceAfterTax => Price * 1.14;

        public TicketType Type { get; set; }
        public Seat Seat { get; set; }


        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;

            ticketCounter++; 
            TicketId = ticketCounter; 
        }

        public static int GetTotalTicketsSold() 
        {
            return ticketCounter;
        }

        public void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | Movie: {MovieName} | Type: {Type} | Seat: {Seat} | Price: {Price:F2} | Total: {PriceAfterTax:F2}");
        }
    }
}