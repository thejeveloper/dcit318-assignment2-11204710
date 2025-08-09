using System;

// ---------------- Inheritance Example ----------------
namespace InheritanceExample
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    public static class Runner
    {
        public static void Run()
        {
            Console.WriteLine("=== Inheritance Example ===");
            Animal genericAnimal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            genericAnimal.MakeSound();
            dog.MakeSound();
            cat.MakeSound();
            Console.WriteLine();
        }
    }
}

// ---------------- Abstract Class Example ----------------
namespace AbstractClassesExample
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(double radius) => Radius = radius;
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public override double GetArea() => Width * Height;
    }

    public static class Runner
    {
        public static void Run()
        {
            Console.WriteLine("=== Abstract Class Example ===");
            Shape circle = new Circle(5);
            Console.WriteLine("Circle Area: " + circle.GetArea());

            Shape rectangle = new Rectangle(4, 6);
            Console.WriteLine("Rectangle Area: " + rectangle.GetArea());
            Console.WriteLine();
        }
    }
}

// ---------------- Interface Example ----------------
namespace InterfacesExample
{
    interface IMovable
    {
        void Move();
    }

    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    public static class Runner
    {
        public static void Run()
        {
            Console.WriteLine("=== Interface Example ===");
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            car.Move();
            bicycle.Move();
            Console.WriteLine();
        }
    }
}

// ---------------- Main Program ----------------
class Program
{
    static void Main(string[] args)
    {
        InheritanceExample.Runner.Run();
        AbstractClassesExample.Runner.Run();
        InterfacesExample.Runner.Run();
    }
}
