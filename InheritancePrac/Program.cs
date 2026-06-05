using System;

namespace InheritancePrac
    {
    public class A
    {
        private int x = 10;

        public A() {
            Console.WriteLine("Constructore BASE");
        }
        protected int GetX() { return x; }

        public virtual void Show()
        {
            Console.WriteLine("A");
        }

    }
    public class B : A
    {
        public B() : base() 
        {  Console.WriteLine("B Constructor"); }
        public void Display()
        {
            Console.Write(GetX());
        }
        public override void Show()
        {
            
            
            Console.WriteLine("b");
        }
    }
    public class C : B
    {
        public C() : base()
        {  Console.WriteLine("C constrcutor"); }
        public new void Show()
        {
            Console.WriteLine("C");
        }
    }

    public class Program {
          
        public static void Main(string[] args)
        {
            
            A obj2 = new A();
            C obj3 = new C();
            obj3.Show();
            obj2.Show();
            
        }
    }
}