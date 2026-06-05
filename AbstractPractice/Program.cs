using System;
namespace AbstractPractice
{
   
    public abstract class Shape
    {
        public void Display()
        {
            Console.WriteLine("This is a shape.");
        }
        public abstract double Area();
    }
    public class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            this.Radius = radius;
        }
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
           Shape shape = new Circle(5);
            shape.Display();
            Console.WriteLine("Area of the circle: " + shape.Area());
        }
    }
}