using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatesPrac
{
    delegate int MathOp(int a, int b);
    delegate bool CheckOp(int a);
    delegate string StringOp(string s);
    delegate void PrintOP(string s);

    
    internal class Porgram
    {
        static async Task Main(string[] args)
        { 
            MathOp add= (a, b) => a + b;
            MathOp sub= (a,b)=> a >b ? a - b : b - a;
            MathOp mathOp = (a, b) => a < b ? b : a;
            Console.WriteLine(mathOp(4, 2));
            Console.WriteLine(add(4, 2));
            Console.WriteLine(sub(4, 2));   
            CheckOp check= (a) => a % 2 == 0;
            if(check(4))
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }
             StringOp stringOp = (s) => s.ToUpper();
             Console.WriteLine(stringOp("hello"));
             PrintOP printOP = (s) => Console.WriteLine(s);
             printOP("Hello World");
            

        }
    }
}
