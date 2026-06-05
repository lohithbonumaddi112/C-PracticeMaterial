using System;

namespace AsyncAwait
{
    public class Program
    {
        static async void cood() {
            Console.WriteLine("Code method invoked");
            await Task.Delay(2000);
            Console.WriteLine("Code method completed");
        }
        static async Task Cofee()
        {
            Console.WriteLine("Making coffee...");
            await Task.Delay(2000); // Simulating time-consuming operation
            Console.WriteLine("Coffee is ready!");
        }
        static async Task Tea()
        {
            Console.WriteLine("Making tea...");
            await Task.Delay(3000); // Simulating time-consuming operation
            Console.WriteLine("Tea is ready!");
        }
        static async Task<string> Toast()
        { 
            Console.WriteLine("Making toast...");
            await Task.Delay(1000); // Simulating time-consuming operation
            return "Toast is ready!";
        }
        static async Task<int> Exc(int a,int b) { 
            await Task.Delay(1000);
            if (b== 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            else
            {
                int result = a / b;
                Console.WriteLine($"Result of {a} divided by {b} is: {result}");
                return result;
            }

        }
        static async Task Main(string[] args)
        {
            try
            {
                cood();
                Console.WriteLine("Enter Num2");
                int a = 10;
                int b = Convert.ToInt32(Console.ReadLine());
                Task<int> excTask = Exc(a, b);
                await excTask;
            }
            catch (DivideByZeroException ex) { Console.WriteLine(ex.Message); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { Console.WriteLine("Execution completed."); }
            Console.WriteLine("Before calling the asynchronous method.");

            Task coffeeTask = Cofee();
            Task teaTask = Tea();
            Task<string> toastTask = Toast();
            await Task.Run(() => Console.WriteLine("Doing other work while waiting for tasks to complete..."));
            await coffeeTask;
            await Task.WhenAny(coffeeTask, teaTask,toastTask);
            Console.WriteLine("One of the tasks is completed, waiting for the others to complete...");
            Console.WriteLine(toastTask.Result);
            // Now wait for ALL together!
            await Task.WhenAll(coffeeTask, teaTask, toastTask);
             // Await the toast task to get the result

            Console.WriteLine("After calling the asynchronous method.");
            Console.WriteLine("1 — Before await");

            // Main PAUSES here
            // But thread runs OtherTask!
            Task other = OtherTask();    // starts immediately but need time to complete so !
           
            Console.WriteLine("3 — Other task started but After await");
            await other;
        }

        static async Task OtherTask()
        {
            await Task.Delay(1000);
            Console.WriteLine("2 — OtherTask ran DURING Main's wait!");
        }

    }
       
    }
