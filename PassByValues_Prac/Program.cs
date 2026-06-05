using System;

namespace PassByValues_Prac
{ public class Program
    {
        //pass by ref
        static void Increment(ref int x)
        {
            x++;
        }
        static void swap(ref int x, ref int y) { 
        int temp= x;
            x= y; 
            y= temp;
        }
        static void Test(ref int x)
        {
            x = 20;
            x = x + 10;
        }
        //pass by out
        static void GetNumber(out int x)
        {
            x = 100;   // MUST assign before method ends
        }
        
        static void calc(int a, int b, out int sum, out int product)
        {
            sum = a + b;
            product = a * b;
        }
        //pass by param
        static void Print(string message, params int[] numbers)
        {
            Console.WriteLine(message);
            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }
        }
        static void Main(string[] args)
        {
            //pass by ref
            int a = 5;
            Increment(ref a);
            Console.WriteLine(a);

            Test(ref a);
            Console.WriteLine(a);
            //pass by out
            GetNumber(out a);
            Console.WriteLine(a);

          int  x = 6,y = 5;
            swap(ref x, ref y);
            Console.WriteLine(x);
            Console.WriteLine(y);
            //pass by out
            calc(5, 10, out int sum, out int product);
            Console.WriteLine(sum);
            Console.WriteLine(product);
            //pass by param
            Print("The numbers are:", 1, 2, 3, 4, 5);
            Print("The numbers are:", new int[] { 10, 20, 30 });

        }
    }
}