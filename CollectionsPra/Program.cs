using System;
using System.Collections.Generic;
using System.Timers;
namespace CollectionsPra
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
    public class AsendingComparer : IComparer<int>
    {

        public int Compare(int x, int y)        
        {
            Console.WriteLine($"Comparing {x} and {y}");

            if (x < y)
            {
                Console.WriteLine($"{x} comes first it returns -1");
                return -1;
            }
            else if (x > y)
            {
                Console.WriteLine($"{y} comes first it returns 1");
                return 1;
            }
            else
            {
                Console.WriteLine($"{x}Equal{y} it returns 0");
                return 0;
            }
        }
    }

    public class DescendingComparer : IComparer<string> { 
        public int Compare(string? x, string? y)
        {
            if( x == null) return 0;
            if( y == null ) return 0;
            return x.CompareTo(y);
        }

    }

    public class Program
    {
        static void Main(string[] args)
        {

            //Stack
            Stack<string> tk = new Stack<string>();
            tk.Push("Hello");
            tk.Push("World");
            Console.WriteLine("Top of stack: " + tk.Peek());
            Console.WriteLine(tk.Pop());
            Console.WriteLine(tk.Pop());
            //Queue
            Queue<string> q = new Queue<string>();
            q.Enqueue("Person1");
            q.Enqueue("Person2");
            q.Enqueue("Person3");
            Console.WriteLine("Front of queue: " + q.Peek());
            Console.WriteLine(q.Dequeue());
            Console.WriteLine(q.Dequeue());
            Console.WriteLine(q.Dequeue());
            //Dictionary
            Dictionary<string, int> dict = new Dictionary<string, int>();
            dict.Add("John", 28);
            dict["Alice"] = 30;
            dict["Bob"] = 25;
            dict["Charlie"] = 35;
            Console.WriteLine("Alice's age: " + dict["Alice"]);
            dict["Alice"] = 31;
            Console.WriteLine("Alice's new age: " + dict["Alice"]);
            if (dict.ContainsKey("Alice"))
            {
                Console.WriteLine("Alice is in the dictionary.");
            }
            else
            {
                Console.WriteLine("Alice is not in the dictionary.");
            }
            foreach (var kvp in dict)
            {
                Console.WriteLine(kvp.Key + " is " + kvp.Value + " years old.");

            }
            //list
            List<string> list = new List<string>();
            list.Add("Hello");
            list.Add("World");
            list.Add("!");
            Console.WriteLine(list[0]);
            foreach (string item in list)
            {
                Console.WriteLine(item);
            }
            list.Sort();
            IList<string> list2 = new List<string>();
            list2.Add("Banana");
            list2.Add("Apple");
            list2.Add("Cherry");
            foreach (string item in list2)
            {
                Console.WriteLine(item);

            }
            list2.RemoveAt(0);
            if (list2.Contains("Banana"))
            {
                Console.WriteLine("Banana is in the list.");
            }
            else
            {
                Console.WriteLine("Banana is not in the list.");
            }
            Console.WriteLine(list2.Count);
            list2.Clear();
            if (list2.Count == 0)
            {
                Console.WriteLine("The list is empty.");
            }
            else
            {
                Console.WriteLine("The list is not empty.");
            }
            IDictionary<string, int> dict2 = new Dictionary<string, int>();
            dict2.Add("John", 28);
            dict2["Alice"] = 30;
            dict2["Bob"] = 25;
            dict2["Charlie"] = 35;
            foreach (KeyValuePair<string, int> kvp in dict2)
            {
                Console.WriteLine(kvp.Key + " is " + kvp.Value + " years old.");
            }
            foreach (var kvp in dict2.Keys)
            {
                Console.WriteLine(kvp);
            }
            foreach (var kvp in dict2.Values)
            {
                Console.WriteLine(kvp);
            }
            dict2.Remove("Alice");
            if (dict2.ContainsKey("Alice"))
            {
                Console.WriteLine("Alice is in the dictionary.");
            }
            else
            {
                Console.WriteLine("Alice is not in the dictionary.");

            }
            if (dict2.TryGetValue("Bob", out int age))
            {
                Console.WriteLine("Bob's age is " + age);
            }
            else
            {
                Console.WriteLine("Bob is not in the dictionary.");

            }
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee { Id = 1, Name = "Dheeru", FirstName = "Dheerendhar", LastName = "Reddy", Title = "QA Engineer", Age = 28 });
            employees.Add(new Employee { Id = 2, Name = "Nithin", FirstName = "Nithin", LastName = "Puli", Title = "SAP Consultant Engineer", Age = 30 });
            employees.Add(new Employee { Id = 3, Name = "Vishnu", FirstName = "Vishnu Vardhan", LastName = "Reddy", Title = "Product Manager", Age = 25 });
            employees.Add(new Employee { Id = 3, Name = "Sandeep", FirstName = "Sandeep", LastName = "Boddu", Title = "QA Engineer", Age = 22 });
            foreach (Employee emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}");
            }
            var EmpSortFirstName = employees.Where(e => e.Name==e.FirstName);
            foreach (Employee emp in EmpSortFirstName) {Console.WriteLine($"{emp.Name} has same Name and First Name\n"+ $"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            var EmpSortAge = employees.OrderBy(e => e.Age);
            foreach (Employee emp in EmpSortAge) {Console.WriteLine( $"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            Console.WriteLine("Employees sorted by Age in ascending order:");
            var EmpSortTitle = employees.OrderByDescending(e => e.Title);
            Console.WriteLine("Employees sorted by Title in descending order:");

            foreach (Employee emp in EmpSortTitle) {Console.WriteLine( $"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            Console.WriteLine("------------------------------------------------------");
            var EmpSortName = employees.FirstOrDefault(e => e.Id == 1);
            if (EmpSortName != null)
            {
                Console.WriteLine( $"ID: {EmpSortName.Id}, Name: {EmpSortName.Name}, Title: {EmpSortName.Title}, Age: {EmpSortName.Age}");
            }
            var EmpQACount = employees.Count(e=> e.Title == "QA Engineer");
            Console.WriteLine($"Number of Employees with Title 'QA Engineer': {EmpQACount}");
            var EmpAgeGreaterThan25 = employees.Where(e => e.Age > 25);
            Console.WriteLine("Employees with Age greater than 25:");
            foreach (Employee emp in EmpAgeGreaterThan25) { Console.WriteLine( $"ID: {emp.Id}, Name: {emp.Name}, Title: {emp.Title}, Age: {emp.Age}"); }
            var EmpSelectName= employees.Select(e => e.Name );
            Console.WriteLine("Names of all Employees:");
            foreach (string? name in EmpSelectName) { Console.WriteLine(name); }
            var EmpAgeExists = employees.Any(e => e.Age > 30);
            Console.WriteLine($"Is there any employee with Age greater than 30? {EmpAgeExists}");
            Console.WriteLine("------------------------------------------------------");
            SortedList<int, int> sortedEmployees = new SortedList<int, int>(new AsendingComparer());
            sortedEmployees.Add(3, 30);
            sortedEmployees.Add(1, 10);
            sortedEmployees.Add(2, 20);
            foreach (KeyValuePair<int, int> kvp in sortedEmployees)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");

            }
        }
    }
}