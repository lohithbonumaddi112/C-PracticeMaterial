using System;
namespace DelegateFuncAction
{
    class Program
    {   
        static void Calculate(int a, int b, Func<int, int, int> func) 
        {
            Console.WriteLine("Calculated value: " + func(a, b));
        }
        static void Process(string s, Action<string> action) { 
            action(s);
        }
        static void EmailSent(string email)=>Console.WriteLine("Email sent for: " + email);
        static void LogMessage(string message) => Console.WriteLine("Email Verified for : " + message);
        static void SmSSent(string number) => Console.WriteLine("SMS sent for: " + number);
        
        static void Main(string[] args)
        {
            // Using Func to perform calculations by 
            Func<int,int,int> AddFunc = (x, y) => x + y;
            Func<int, int, int> MultiplyFunc = (x, y) => x * y;
            Func<int, int, int> MaxFunc = (x, y) => x > y ? x : y;
            
            Console.WriteLine("Addition: " + AddFunc(5, 10));
            Console.WriteLine("Multiplication: " + MultiplyFunc(5, 10));
            Console.WriteLine("Max Number: " + MaxFunc(5, 10));
             Calculate(5, 10, AddFunc);
           Calculate(5, 10, MultiplyFunc);
            Calculate(5, 10, MaxFunc);


            Action<string> PrintAction = message => Console.WriteLine("Action executed: " + message);
            Action<string> UpperAction = message => Console.WriteLine("Capitals: " + message.ToUpper());
            Action<int> SquareAction = number => Console.WriteLine("Square: " + (number * number));
            Action<string> EmailValidation= v=> Console.WriteLine("Email is valid: " + (v.Contains("@") && v.Contains(".") ? "Yes" : "No"));
            PrintAction("Hello, World!");
            UpperAction("Hello, World!");
                        SquareAction(5);
            Process("Hello, Action!", PrintAction);
            Process("Hello, Upper Action!", UpperAction);
            Process("SWADAS21@GMAIL.COM", EmailValidation);

            Action<string>? OrderAction = LogMessage;
            OrderAction += EmailSent; 
            OrderAction += SmSSent;

            OrderAction("Order #123 placed!");

            OrderAction -= LogMessage;
            OrderAction?.Invoke("Order #123 placed again!");

            Action<string>? ProcessAction = s => Console.WriteLine("Processing 1: " + s);
            ProcessAction+=s=> Console.WriteLine("Processing 2: " + s);
            ProcessAction+=s=> Console.WriteLine("Processing 3: " + s);
            ProcessAction("Test processing");
        }
    }
}