using System;

namespace MovieBookingSystem
{
    
    enum TicketType { Standard, VIP, IMAX }

  
    struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString() => $"{Row}{Number}";
    }

    // 3. Ticket Class
    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;
        private double Price;

     
        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        
        public Ticket(string movieName) : this(movieName, TicketType.Standard, new Seat('A', 1), 50.0) { }

        public double CalcTotal(double taxPercent)
        {
            return Price * (1 + taxPercent / 100);
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0; 
            }
        }

        public void PrintTicket(double taxPercent)
        {
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine($"Seat     : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent):F2}");
        }
    }

    class Program
    {
        static void Main()
        {
            // --- User Input Section ---
            Console.Write("Enter Movie Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine().ToUpper());

            Console.Write("Enter Seat Number: ");
            int num = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

           
            Ticket myTicket = new Ticket(name, type, new Seat(row, num), price);

            // --- Display Section ---
            Console.WriteLine("\n===== Ticket Info =====");
            myTicket.PrintTicket(14); // Using 14% tax as per your screenshot

            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine($"Discount Before : {discount:F2}");

            myTicket.ApplyDiscount(ref discount); 

            Console.WriteLine($"Discount After  : {discount:F2}");
            myTicket.PrintTicket(14);
        }
    }
}