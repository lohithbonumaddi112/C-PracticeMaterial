    using System;

    namespace InterfacePrac
    {
        interface ISwimmable
        {
            void Swim();
        }
        interface IFlyable
        {
            void Fly();
        }
    
        public interface IAnimal
        {
            void Speak();
            string getName();
        }
        public abstract class  Animal:IAnimal

        {
            public void Breath() {
                Console.WriteLine("Breathing...");
            }
            public abstract string getName();
            public abstract void Speak();
        }

        public class Dog : Animal {

            public  override void Speak() {
                Console.WriteLine("Woof Woof");
            }
            public override string getName() {
                return "Dog";
            }
        }
    

    
        public class Cat : Animal {
            public override string getName() { return "Cat"; }
            public override void Speak() { 
                Console.WriteLine("Meow Meow");
            }    
        }
        public class Bird : Animal
        {
            public override string getName() { return "Bird"; }
            public override void Speak() { Console.WriteLine("Kich Kich"); }
        }
    
        public class Duck:Animal, ISwimmable, IFlyable
        {
            public override string getName() { return "Duck"; }
            public override void Speak() { Console.WriteLine("Quack Quack"); }
            public void Swim() { Console.WriteLine("Duck is swimming"); }
            public void Fly() { Console.WriteLine("Duck is flying"); }
        
        
        }
    public class  AnimalManager<T> where T:IAnimal
    {
        private List<T> _animals = new List<T>();
        public void Add(T animal)
        {
            _animals.Add(animal);
        }

        public void ShowAll()
        {
            foreach (T animal in _animals)
            {
                Console.WriteLine($"This is {animal.getName()}");
                animal.Speak();
                Console.WriteLine("------------");
            }
        }
    }
    public class Program
        {
      
            static void Main(string[] args) {
                List<IAnimal> animals = new List<IAnimal>();
                animals.Add(new Dog());
                animals.Add(new Cat());
                animals.Add(new Bird());
                animals.Add(new Duck());
                foreach (IAnimal animal in animals) {
                    Console.WriteLine($"This is a {animal.getName()}");
                    animal.Speak();
                    Console.WriteLine("------------------------------");
                }
               Duck duck = new Duck();
               duck.Swim();
               duck.Fly();
               Dog dog = new Dog();
               dog.Breath();
          
                dog.Speak();
               Animal dog2 = new Dog();
                dog2.Breath();
              
                    dog2.Speak();
                IAnimal dog3 = new Dog();
               
                dog3.Speak();

            AnimalManager<Dog> dogs = new AnimalManager<Dog>();
            dogs.Add(new Dog());
            dogs.Add(new Dog());
            dogs.ShowAll();

            AnimalManager<Cat> cats = new AnimalManager<Cat>();
            cats.Add(new Cat());
            cats.ShowAll();
            AnimalManager<Bird> birds = new AnimalManager<Bird>();
            birds.Add(new Bird());
            birds.ShowAll();






        }

        }
    }