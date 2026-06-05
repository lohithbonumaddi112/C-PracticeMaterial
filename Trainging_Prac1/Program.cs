using System;
using System.Collections.Generic;


namespace Variables_prac
{
    //Struct in C#
    
    struct Car
    {
        public string Brand;
        public string Model;
        public double price;

    }
    class Engine { public int HorsePower; }
    struct Car2 { public string Brand; public Engine engine; }
    class Program
    {
        //ENUM in C#
        //enum is a value type that represents a set of named constants.
        //It is used to define a group of related constants that can be represented as a single type. Enums are useful for improving code readability and maintainability by providing meaningful names for constant values.
        //enum is defined using the enum keyword, followed by the name of the enum and a list of named constants enclosed in curly braces.
        //By default, the underlying type of an enum is int, and the values of the named constants are assigned sequentially starting from 0. However, you can specify a different underlying type and assign specific values to the named constants if needed.
        //enum can be used in various scenarios, such as representing states, options, or categories in a program. They can also be used in switch statements and other control flow structures to make the code more readable and maintainable.
        //enumcan be defined at the namespace level or within a class or struct. When defined within a class or struct, the enum is considered a nested type and can be accessed using the containing type's name as a qualifier.
        //enum can also have methods, properties, and fields, just like any other type in C#. This allows you to add functionality to your enums and make them more versatile in your code.
        //enum can be used with the [Flags] attribute to create a bit field, which allows you to combine multiple values using bitwise operations. This is useful for representing combinations of options or states in a compact and efficient way.

        enum Weeks
        {
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday
        };
        static void Main(string[] args)
        {

            //struct examples
            Car car = new Car();
            car.Model = "m";
            car.price = 100;
            car.Brand = "BMS";
            Car car2 = new Car();
            car2.Model = "m";
            car2.price = 500;
            car2.Brand = "BMW";
            Console.WriteLine("{0},{1}", car.price, car2.price);
            Car car3 = car2;
            Console.WriteLine("{0},{1}", car3.price, car2.price);
            //Adavanced struct example
            Car2 car21= new Car2();
            car21.engine = new Engine();
            car21.engine.HorsePower = 100;
            Car2 car22 = car21;
            car22.engine = new Engine();
            car22.engine.HorsePower = 200;
            Console.WriteLine("{0},{1}", car21.engine.HorsePower, car22.engine.HorsePower);
            Console.WriteLine(car21.engine.HorsePower);


            // accessing the enum values
            Console.WriteLine("The value of Sunday is: {0}", Weeks.Sunday);
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("The value of {0} is: {1}", (Weeks)i, i);
            }
            // This program demonstrates the use of various data types in C# and prints their values to the console.
            int Inete = 10;
            Console.WriteLine(Inete);
            float Flt = 20.5f;
            Console.WriteLine(Flt);
            Double Dbl = 30.5;
            Console.WriteLine(Dbl);
            long Lng = 10000000000;
            Console.WriteLine(Lng);
            char Ch = 'A';
            Console.WriteLine(Ch);
            String Str = "Hello, World!";
            Console.WriteLine(Str);
            bool Bl = true;
            Console.WriteLine(Bl);
            byte Byt = 255;
            Console.WriteLine(Byt);
            short Sht = 32767;
            Console.WriteLine(Sht);
            decimal Dcm = 100.5m;
            Console.WriteLine(Dcm);
            //Implicitly typed conversion   
            int ImplicitInt = 100;
            double ImplicitDouble = ImplicitInt; // Implicit conversion from int to double  
            Console.WriteLine("Implicity conversion done from Int to Double & result : {0}", ImplicitDouble);
            //Explicitly typed conversion
            double ExplicitDouble = 200.675;
            Console.WriteLine("Enter an Double");
            double UserInputDouble = Convert.ToDouble(Console.ReadLine());
            int unserInt = (int)UserInputDouble; // Explicit conversion from double to int
            Console.WriteLine("Explicitly conversion done from Double to Int & result : {0}", unserInt);
            int ExplicitInt = (int)ExplicitDouble; // Explicit conversion from double to int
            Console.WriteLine("Explicitly conversion done from Double to Int & result : {0}", ExplicitInt);

            // Using string interpolation to print values
            int inval = 255;
            bool BoolVal = false;
            string StrVal = "Hello";
            Console.WriteLine("Sring Value: {0}\nBool Value: {1}\nInteger : {2} ", StrVal, BoolVal, inval);

            //if-else statement to check the value of inval
            if (inval > 200)
            {
                Console.WriteLine("The value is greater than 200");
            }
            else
            {
                Console.WriteLine("The value is less than or equal to 200");
            }

            //Input from user and decision making
            Console.WriteLine("Enter your age:");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age >= 18) { Console.WriteLine("Adult"); } else if (age < 10 || age < 18) { Console.WriteLine("Tenager"); } else { Console.WriteLine("Child"); }

            // Using switch statement to check the value of StrVal
            Console.WriteLine("Enter your age:");
            string? inputString = Console.ReadLine(); //null value by adding a ? 
            switch (inputString)
            {
                case "Hello":
                    Console.WriteLine("The string is Hello");
                    break;
                case "World":
                    Console.WriteLine("The string is World");
                    break;
                default:
                    Console.WriteLine("The string is neither Hello nor World");
                    break;
            }
        }
    }
}