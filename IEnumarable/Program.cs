using System;
using System.Collections.Generic;

namespace InterfacePrac
{
    public class Zoo:IEnumerable<string>
    {
        private List<string> _animals = new List<string>()
        {
            "--Lion", "Tiger", "Elephant---"
        };
        private List<string> _moreAnimals = new List<string>()
        {
            "--Giraffe", "Zebra", "Hippo---"
        };
        public IEnumerator<string> GetEnumerator()
        {
            foreach (var animal in _animals) { yield return animal; }
            foreach (var s in _moreAnimals) { yield return s; }

        }
        System.Collections.IEnumerator
        System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // My own collection class
    public class MyAnimals : IEnumerable<string>
    {

       
        // Just a simple list inside
        private List<string> _animals = new List<string>()
        {
            "Dog", "Cat", "Bird"
        };

        // IEnumerable asks ONE thing → give me GetEnumerator()
        public IEnumerator<string> GetEnumerator()
        {
            return _animals.GetEnumerator(); // borrow from List!
        }

        // Ignore this for now — just copy paste it
        System.Collections.IEnumerator
        System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>();
            list.Add("Hello");
            list.Add("World");
            list.Add("!");
            MyAnimals myAnimals = new MyAnimals();
            Zoo myZoo = new Zoo();

            // foreach works now! Because MyAnimals : IEnumerable
            foreach (string animal in myAnimals)
            {
                Console.WriteLine(animal);
            }
            foreach(string s in myZoo)
            {
                Console.WriteLine(s);
            }
            IEnumerator<string> enumera = list.GetEnumerator();
            while (enumera.MoveNext()) { Console.WriteLine("Current: " + enumera.Current); }
            enumera.Reset();
            while (enumera.MoveNext()) { Console.WriteLine("Current: " + enumera.Current); }
            }
    }
}