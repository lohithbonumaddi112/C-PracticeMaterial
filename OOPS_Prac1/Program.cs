using System;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
// Abstracion and Encapsulation in C#
namespace OOPS_Prac1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //this is instance of the class Employee
            Employee employee = new Employee();
            //Static class members can be accessed directly using the class name without creating an instance of the class
            Comapany_Info.DisplayCompanyInfo();
            Comapany_Info.DisplayCompanyPolicy();
            
            string? name;
            string? department;
            int id;
            double salary;
            
            Console.WriteLine("Welcome to OOPS Practice!");
            Console.WriteLine("Creating an Employee object... Please enter You details");
            Console.WriteLine("Enter Employee ID:");
                      
            employee.IntCheck(out id);
            id=employee.Id;

            Console.WriteLine("Enter Employee Name:");
            name = Console.ReadLine();
            employee.StringNullCheck(name);
            employee.Name = name;
            Console.WriteLine("Enter Employee Salary:");
            salary = Convert.ToDouble(Console.ReadLine());
            employee.Salary = salary;
            Console.WriteLine("Enter Employee Age:");
            int age = Convert.ToInt32(Console.ReadLine());
            employee.Age = age;
            Console.WriteLine("Enter Employee Department:");
            department = Console.ReadLine();
            employee.StringNullCheck(department);
            employee.Department = department;
            Console.WriteLine("Enter Employee Experience in years:");
            int experience = Convert.ToInt32(Console.ReadLine());
            employee.Experience = experience;
            // Display employee information and calculate bonus
            employee.DisplayInfo();
            double bonus = employee.bouns(employee.Experience, employee.Salary);
            Console.WriteLine(employee.currentChecker);
            if (bonus > 0)
            {
                
                Console.WriteLine($"Congratulation you got bonus of : {bonus}");
            }
            else
            {
                Console.WriteLine("Sorry you need more experience to get a bonus.");
            }
        }
    }
    // Define a Car class with properties and a method
    class Employee
    {
        //Varibeles and properties of the class
        public readonly string  currentChecker ="Checking Bonus Eligibility";
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }
        public int Age { get; set; }
        public string? Department { get; set; }
        public int Experience { get; set; } = 0;
        //constructor of the class
        public Employee() { }
        //Parameterized constructor of the class
        public Employee(int id, string name, double salary, int age, string department, int experience)
        {
            Id = id;
            Name = name;
            Salary = salary;
            Age = age;
            Department = department;
            Experience = experience;
        }
        //Return method to calculate bonus based on experience and salary
        public double bouns(int s, double d)
        {

            if (s > 5) { return d * 0.2; } else { return 0; }

        }

        //Method to display employee information
        public void DisplayInfo()
        {
            
            Console.WriteLine($"Employee Information: ID={Id}, Name={Name}, Salary={Salary}, Age={Age}, Department={Department}");
        }
        public void StringNullCheck(string? value)
        {
            do
            {
                string nameofValue = nameof(value);

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("{0}Cannot be empty. Try again.", nameofValue);
                    value = null;
                    value = Console.ReadLine();
                }
                else if (!value.All(char.IsLetter))
                {
                    Console.WriteLine("{0}Cannot contain numbers or special characters. Try again.", nameofValue);
                    value = null;
                    value = Console.ReadLine();
                }

            } while (value == null);
           

        }
        public void IntCheck(out int value)
        {
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }

        }
        public void DoubleCheck(out double value)
        {
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
        

    }

    static class Comapany_Info
    {
        public static string CompanyName { get; set; } = "Tech Solutions Inc.";
        public static string Location { get; set; } = "New York, USA";
        public static int EstablishedYear { get; set; } = 2005;
        public static readonly string CompanyMotto = "Innovating the Future";
        public static void DisplayCompanyInfo()
        {
            Console.WriteLine($"Company Name: {CompanyName}");
            Console.WriteLine($"Location: {Location}");
            Console.WriteLine($"Established Year: {EstablishedYear}");
        }
        public const string CompanyPolicy = "All employees must adhere to the company's code of conduct and ethics.";
        public static void DisplayCompanyPolicy() 
        {
            Console.WriteLine($"Company Policy: {CompanyPolicy}");


        }
    }
}