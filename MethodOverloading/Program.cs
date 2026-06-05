using System;
namespace MethodOverloading 
{ public class Program
    {
        static int Add(int a, int b)
        {
            return a + b;
        }
        static double Add(double a, double b)
        {
            return a + b;
        }
        static string Add(string a, string b)
        {
            return a + b;
        }
        //Method overloading is a feature in C# that allows you to define multiple methods with the same name but different parameters. This can be useful for providing different ways to perform the same operation or for handling different types of input.
        //In C#, method overloading is achieved by defining multiple methods with the same name but different parameter lists. The compiler determines which method to call based on the number and types of arguments passed to the method.
        //Method overloading can be used to improve code readability and maintainability by allowing you to use the same method name for related operations, while still providing flexibility in how those operations are performed.
        //When overloading methods, it is important to ensure that each method has a unique parameter list, as the compiler will not be able to determine which method to call if there are multiple methods with the same name and parameter list.
        static void Main(string[] args)
        {
            Console.WriteLine(Add(5, 10)); // Output: 15
            Console.WriteLine(Add(5.5, 10.5)); // Output: 16
            Console.WriteLine(Add("Hello, ", "world!")); // Output: Hello, world!
            string[] veg = { "Tomato", "Potato", "Onion" };
            string[] veggies = veg;

            veggies[1] = "Ramen";

            Console.WriteLine(veg[1]);
        }
       
    }

}