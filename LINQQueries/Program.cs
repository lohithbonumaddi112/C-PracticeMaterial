using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQQueries
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Title { get; set; }
        public int Age { get; set; }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee { Id = 1, Name = "Dheeru", FirstName = "Dheerendhar", LastName = "Reddy", Title = "QA Engineer", Age = 28 });
            employees.Add(new Employee { Id = 2, Name = "Nithin", FirstName = "Nithin", LastName = "Puli", Title = "SAP Consultant Engineer", Age = 30 });
            employees.Add(new Employee { Id = 3, Name = "Vishnu", FirstName = "Vishnu Vardhan", LastName = "Reddy", Title = "Product Manager", Age = 25 });
            employees.Add(new Employee { Id = 3, Name = "Sandeep", FirstName = "Sandeep", LastName = "Boddu", Title = "QA Engineer", Age = 22 });
            foreach (Employee emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}");
            }


            //Where
            var EmpSortFirstName = employees.Where(e => e.Name == e.FirstName);
            foreach (Employee emp in EmpSortFirstName) { Console.WriteLine($"{emp.Name} has same Name and First Name\n" + $"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            //OrderBy
            var EmpSortAge = employees.OrderBy(e => e.Age);
            foreach (Employee emp in EmpSortAge) { Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            Console.WriteLine("Employees sorted by Age in ascending order:");
            //OrderByDescending
            var EmpSortTitle = employees.OrderByDescending(e => e.Title);
            Console.WriteLine("Employees sorted by Title in descending order:");
            foreach (Employee emp in EmpSortTitle) { Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            Console.WriteLine("------------------------------------------------------");
            //FirstOrDefault
            var EmpSortName = employees.FirstOrDefault(e => e.Id == 1);
            if (EmpSortName != null)
            {
                Console.WriteLine($"ID: {EmpSortName.Id}, Name: {EmpSortName.Name}, Title: {EmpSortName.Title}, Age: {EmpSortName.Age}");
            }
            var EmpQACount = employees.Count(e => e.Title == "QA Engineer");
            Console.WriteLine($"Number of Employees with Title 'QA Engineer': {EmpQACount}");
            //where
            var EmpAgeGreaterThan25 = employees.Where(e => e.Age > 25);
            Console.WriteLine("Employees with Age greater than 25:");
            foreach (Employee emp in EmpAgeGreaterThan25) { Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            //Select
            var EmpSelectName = employees.Select(e => e.Name);
            Console.WriteLine("Names of all Employees:");
            foreach (string? name in EmpSelectName) { Console.WriteLine(name); }
            //Any
            var EmpAgeExists = employees.Any(e => e.Age > 30);
            if (EmpAgeExists)
            {
                Console.WriteLine("Employees is in list with Age greater than 30.");
            }
            else { Console.WriteLine("No Employees in list with Age greater than 30."); }
            //GroupBy
            var EmpGroupByTitle = employees.GroupBy(e => e.Title);
            foreach (var group in EmpGroupByTitle)
            {
                Console.WriteLine($"Title: {group.Key}");
                foreach (var emp in group)
                {
                    Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Age: {emp.Age}");
                }
            }
            //list
            var EmpGroupByQA = employees.Where(e => e.Title == "QA Engineer")
                                        .ToList();
            Console.WriteLine("Employees with Title 'QA Engineer':");
            foreach (var emp in EmpGroupByQA) { Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Age: {emp.Age}"); }
            //sum,avg,min,max
            var EmpAgeSum = employees.Sum(e => e.Age);
            var EmpAgeAvg = employees.Average(e => e.Age);
            var EmpAgeMin = employees.Min(e => e.Age);
            var EmpAgeMax = employees.Max(e => e.Age);
            Console.WriteLine($"Sum of Ages: {EmpAgeSum}");
            Console.WriteLine($"Average Age: {EmpAgeAvg}");
            Console.WriteLine($"Minimum Age: {EmpAgeMin}");
            Console.WriteLine($"Maximum Age: {EmpAgeMax}");
            var em = from e in employees
                     where e.Name == e.FirstName
                     select e;
            foreach (Employee emp in em)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}");
            }
            var em2 = from e in employees
                      where e.LastName == "Reddy"
                      select e;
            foreach (Employee emp in em2) { Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }

            var em3= from e in employees
                     select new { e.Name, e.Title };
            Console.WriteLine("Names and Titles of all Employees:");
            foreach (var emp in em3) { Console.WriteLine($"Name: {emp.Name}, Title: {emp.Title}"); }
            var cpm4 = from e in employees
                       where e.Age > 25
                       select new { FullName = e.Name, IsSenior=e.Age>27 };

            foreach (var emp in cpm4)
            {
                Console.WriteLine($"Full Name: {emp.FullName}, Is Senior: {emp.IsSenior}");
            } 

            }
    }
}