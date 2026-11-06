
using System;

namespace StructVsClass
{
    // Value Type
    struct PointStruct
    {
        public int X;
        public int Y;
    }

    class PointClass
    {
        public int X;
        public int Y;
    }
    readonly struct Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            Amount = amount;
        }
    }
    readonly record struct Coordinate(int X, int Y);

    class Program
    {
        static void Main(string[] args)
        {
            // 1. STRUCT - Value Type
            Console.WriteLine("=== STRUCT ===");

            PointStruct s1 = new PointStruct();
            s1.X = 10;
            s1.Y = 20;

            PointStruct s2 = s1;
            s2.X = 99;

            Console.WriteLine($"s1.X = {s1.X}");
            Console.WriteLine($"s2.X = {s2.X}");

            // 2. CLASS - Reference Type
            Console.WriteLine("\n=== CLASS ===");

            PointClass c1 = new PointClass();
            c1.X = 10;
            c1.Y = 20;

            PointClass c2 = c1;
            c2.X = 99;

            Console.WriteLine($"c1.X = {c1.X}");
            Console.WriteLine($"c2.X = {c2.X}");

            // 3. BOXING AND UNBOXING
            Console.WriteLine("\n=== BOXING / UNBOXING ===");

            int number = 50;

            // Boxing: Value Type -> Object
            object boxedNumber = number;

            number = 100;

            // Unboxing: Object -> Value Type
            int unboxedNumber = (int)boxedNumber;

            Console.WriteLine($"Original: {number}");
            Console.WriteLine($"Boxed: {boxedNumber}");
            Console.WriteLine($"Unboxed: {unboxedNumber}");

            Console.WriteLine("\n=== READONLY STRUCT ===");

            Money money = new Money(150m);

            Console.WriteLine($"Amount: {money.Amount}");

            Console.WriteLine("\n=== RECORD STRUCT ===");

            Coordinate p1 = new Coordinate(10, 20);
            Coordinate p2 = new Coordinate(10, 20);

            Console.WriteLine($"p1: {p1}");
            Console.WriteLine($"p2: {p2}");
            Console.WriteLine($"Value equality: {p1 == p2}");

            Coordinate p3 = p1 with { Y = 50 };

            Console.WriteLine($"Original: {p1}");
            Console.WriteLine($"Modified copy: {p3}");
        }
    }
}
