using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using System.Xml.Serialization;

namespace Serialization
{
   
    public class Person
    {
        public string? Name { get; set; }
        public int Age { get; set; }
    }
    public class OEPPurchaseOrder
    {
        public int sender { get; set; }
        public string? receiver { get; set; }
        public int puchaseOrderID { get; set; }
        public decimal documentID { get; set; }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            string? path = @"C:\Users\bonumadd\Downloads\"; 
            //Single Object Serialization and Deserialization using JSON
            Person person = new Person();
            person.Name = "John Doe";
            person.Age = 30;
            string? DataFile = JsonSerializer.Serialize(person);
            Console.WriteLine(DataFile);
            string json = "{\"Age\":22,\"Name\":\"Lohith\"}";
            Person? deserializedPerson = JsonSerializer.Deserialize<Person>(json);
            Console.WriteLine($"Name: {deserializedPerson?.Name}, Age: {deserializedPerson?.Age}");
            File.WriteAllText(path+"person.json", DataFile);
            Console.WriteLine("Json file created successfully at: " + path+"person.json");
            Console.WriteLine("--------------------------------------------------");
            //Multiple Object Serialization and Deserialization using Json

            Console.WriteLine("Serialized People:");
            List<Person> people = new List<Person>
            {
                new Person { Name = "Vishnu", Age = 28 },
                new Person { Name = "Dherru", Age = 35 }
            };  
            string? jsonData = JsonSerializer.Serialize(people);
            Console.WriteLine(jsonData);
            StreamWriter sw = new StreamWriter(path+"people.json");
            using (sw)
            {
                sw.Write(jsonData);
                sw.Close();
            }
            StreamReader sr = new StreamReader(path+"people.json");
            using (sr) { Console.WriteLine(sr.ReadToEnd()); }
            Console.WriteLine("Json file created successfully at: " + path+"people.json");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("Deserialized People:");
            string jsonArray = "[{\"Age\":28,\"Name\":\"Vishnu\"},{\"Age\":35,\"Name\":\"Dherru\"}]";
             List<Person>? deserializedPeople = JsonSerializer.Deserialize<List<Person>>(jsonArray);
            if (deserializedPeople != null)
            {
                Console.WriteLine("Extracted from string");
                foreach (Person persoN in deserializedPeople)
                {
                    Console.WriteLine($"Name: {persoN.Name}, Age: {persoN.Age}");
                }
            }
            string jsonArrayFromFile = File.ReadAllText(path+"people.json");
            List<Person>? DSFromFile=JsonSerializer.Deserialize<List<Person>>(jsonArrayFromFile);
            if (DSFromFile != null)
            {
                Console.WriteLine("Extracted from file");
                foreach (Person persoN in DSFromFile)
                {

                    Console.WriteLine($"Name: {persoN.Name}, Age: {persoN.Age}");
                }
            }
           
        }
    }
}