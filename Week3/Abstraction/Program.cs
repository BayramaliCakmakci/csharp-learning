
using System;

namespace Abstraction
{
    abstract class Shape
    {
        public string Name;

        public Shape(string name)
        {
            Name = name;
        }
        public abstract double CalculateArea();
        
                public void DisplayInfo()
        {
            Console.WriteLine(
                $"{Name} Area: {CalculateArea():F2}");
        }
    }

    class Circle : Shape
    {
        public double Radius;

        public Circle(double radius) : base("Circle")
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            double area = Math.PI * Radius * Radius;
            return area;
        }
    }

    class Rectangle : Shape
    {
        public double Width;
        public double Height;

        public Rectangle(double width, double height): base("Rectangle")
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            double area = Width * Height;

            return area;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Shape shape1 = new Circle(5);
            Shape shape2 = new Rectangle(4, 6);

            shape1.DisplayInfo();
            shape2.DisplayInfo();

        }
    }
}
