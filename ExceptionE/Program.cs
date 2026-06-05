using System;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;

namespace ExceptionE
{
    public class AgeException : Exception
    {
        public AgeException(string message) : base(message)
        {
            
        }
        
    }
    public class EmailException : Exception
    {
        public EmailException(string message) : base(message)
        {      
        }
    }
    public class Program
    {
        public static void ValidateEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.EndsWith("@gmail.com"))
            {
                throw new EmailException("Invalid email format.");
            }
            else
            {
                Console.WriteLine("Valid email: " + email);
            }
        }
        public static void ValidateAge(int age)
        {
            if (age <= 0 )
            {
                throw new AgeException("Age must be between 0 and 120.");
            }
            else if (age > 120)
            {
                throw new AgeException("Age must be between 0 and 120.");
            }
            else
            {
                Console.WriteLine("Valid age: " + age);
            }
        }
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter Email");
                string? email = Console.ReadLine() ?? "";
                ValidateEmail(email);
                Console.WriteLine("Enter Age");
                int age = Convert.ToInt32(Console.ReadLine());
                ValidateAge(age);
                Console.WriteLine("Enter Num1");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Num2");
                int b = Convert.ToInt32(Console.ReadLine());
                int c = a / b;
                Console.WriteLine($"Result: {c}");
            }
            
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Caught DivideByZeroException: " + ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Caught FormatException: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Caught Exception: " + ex.Message);
            }
        }
    }
}