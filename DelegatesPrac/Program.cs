using System;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace DelegatesPrac
{
    delegate int Operation(int a, int b);
    delegate string StringOperation(string s);
    delegate bool CheckString(string s);
    delegate bool CheckNumber(int n);
    static class Operations
    {
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;
        public static int Multiply(int a, int b) => a * b;
        public static int Divide(int a, int b) => b != 0 ? a / b : throw new DivideByZeroException();
        public static void Calculate (int A, int B, Operation op)
        {
            int result = op(A, B);
            Console.WriteLine($"Result: {result}");
        }
    }
    class Program

    {
        static string ToUpper(string s) => s.ToUpper();
        static string ToLower(string s) => s.ToLower();
        static string reverse(string s) => new string(s.ToCharArray().Reverse().ToArray());

        //number methods
        static bool IsEven(int n) => n % 2 == 0;
        static bool IsOdd(int n) => n % 2 != 0;
        static bool ISAdult(int n) => n >= 18;
        //string check methods
        static bool ContainsHello(string s) => s.Contains("Hello");
        static bool EmailCheck(string s) => s.Contains("@") && s.Contains(".com");
        static bool HasSpaces(string s) => s.Contains(" ");

        static void processString(string s, StringOperation op)
        {

            Console.WriteLine($"Processed String: {op(s)}");
        }
        static void checkString(string s, CheckString check)
        {
            Console.WriteLine($"String Checked:{s} : {check(s)}");
        }
        static void StringOperation(int s, CheckNumber c)
        {
            Console.WriteLine($"Number Checked:{s} : {c(s)}");
        }
        static void PrintResult(int result) => Console.WriteLine($"Result: {result}");
        static void Main(string[] args)
        {
            processString("Hello", ToUpper);
            processString("World", ToLower);
            processString("Hello World", reverse);
            StringOperation(4, IsEven);
            StringOperation(5, IsOdd);
            StringOperation(20, ISAdult);
            checkString("Hello World", ContainsHello);
            checkString("112@gmail.com", EmailCheck);
            checkString("Hello World", HasSpaces);

            int a = 3; int b = 5;
            Operation add1 =(a, b) => a + b;
            Operation sub1 =(a, b) => a - b;
            Operation mul= (a, b) => a * b;
            
            Operations.Calculate(a, b, add1);
            Operations.Calculate(a, b, sub1);
            Operations.Calculate(a, b, mul);

            Operation add = Operations.Add;
            Operation subtract = Operations.Subtract;
            Operation multiply = Operations.Multiply;
            Operation divide = Operations.Divide;

            Console.WriteLine($"Add: {add(a, b)}");
            Console.WriteLine($"Subtract: {subtract(a, b)}");
            Console.WriteLine($"Multiply: {multiply(a, b)}");
            try
            {
                Console.WriteLine($"Divide: {divide(a, b)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            try
            {
              Operations.Calculate(a, b, add);
                Operations.Calculate(a, b, subtract);
                Operations.Calculate(a, b, multiply);

            }
            catch (Exception ex) { Console.WriteLine(ex.Message);  }
        }
    }
}