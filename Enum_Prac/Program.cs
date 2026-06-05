using System;
using System.Runtime.CompilerServices;
namespace Enum_Prac
{
    struct Practice
    {
        public byte date;
        public Months Month;
        public int year;
        public Practice(byte date, Months month, int year)
        {
            this.date = date;
            this.Month = month;
            this.year = year;
        }
        public string SetSuffix(byte day) {
            this.date = day;
            if (day < 0 || day > 31)
            {
                return "Invalid date";
            }
            else
            {
                if (day % 100 == 11 || day % 100 == 12 || day % 100 == 13) { return "th"; }
                switch (day % 10)
                {
                    case 1: return "st";
                    case 2: return "nd";
                    case 3: return "rd";
                    default: return "th";
                }
            }
        }
        
             
        public void Display()
        {
             Console.WriteLine($"{date}{SetSuffix(date)} {Month} {year}");
                  
          
        }
    }
    enum Months
    {
        January = 1,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    internal class Program
    {
       
        enum OrderStatus
        {
            Pending = 1,

            Processing,

            Shipped,

            Delivered,

            Cancelled = 10
        }
        
        static void Main(string[] args)
        {
            Practice dat = new Practice();
            Console.WriteLine("Enter date (1-31):");
            dat.date = byte.Parse(Console.ReadLine() ?? "1");
            string suffix = dat.SetSuffix(dat.date);
            if (suffix == "Invalid date")
            {
                Console.WriteLine(suffix);
                return;
            }
            Console.WriteLine("Enter month (1-12) or Month in alphabhets:");
            string? monthInput = Console.ReadLine();
            if (int.TryParse(monthInput, out var month))
            {
                if (Enum.IsDefined(typeof(Months), month))
                {
                    Months months = (Months)month;
                    Console.WriteLine("Selected Month {0} ", months);
                    dat.Month = months;
                   
                }
                else {
                    Console.WriteLine("Invalid Month");
                }
            }
            else if(Enum.TryParse<Months>(monthInput,true,out Months mon))
            {
                Console.WriteLine("You entered Month "+mon.ToString());
                dat.Month = mon;   
               
            }
            else
            {
                Console.WriteLine("Entered Invalid input");
            }
           

            
            
            
            Console.WriteLine("Enter year:");
            dat.year = int.Parse(Console.ReadLine() ?? "2024");
            dat.Display();





            Console.WriteLine("Status of the order:");
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                Console.WriteLine($"{(int)status} - {status}");
            }
            Console.WriteLine("Enter order status code:");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int statusCode))
            {
                  if(Enum.IsDefined(typeof(OrderStatus), statusCode))
                  {
                    OrderStatus status = (OrderStatus)statusCode;
                    Console.WriteLine("You entered: " + status);
                  }
                  else
                  {
                    Console.WriteLine("Invalid status code.");
                  }

            }
            else if(Enum.TryParse<OrderStatus>(input, true, out OrderStatus status))
            {
                Console.WriteLine("You entered: " + status);

            }
            else
            {
                Console.WriteLine("Invalid input.");
            }

        }
    }
}