

using System;

namespace Method_overriding
{
    class Parent
    {
        public virtual void print()

        {
            Console.WriteLine( "This is a method of parent class");
        }

    }
    class child : Parent { 
    
        public override void print()
        {
            Console.WriteLine("This is a method of child class");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            child c =new child();
            c.print();
            Console.ReadLine();
        }
    }
}
