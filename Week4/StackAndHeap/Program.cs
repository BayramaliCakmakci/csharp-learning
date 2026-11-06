
using System;

namespace StackAndHeap
{
    struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    class Person
    {
        public string Name;

        public Person(string name)
        {
            Name = name;
        }
    }

    class Program
    {
        static void ChangeValue(int number)
        {
            number = 100;
        }

        static void ChangeReference(Person person)
        {
            person.Name = "Bob";
        }

        static void ReplaceReference(Person person)
        {
            person = new Person("Charlie");
        }

        static void Main(string[] args)
        {
            // 1. VALUE TYPE
            Console.WriteLine("=== VALUE TYPE ===");

            Point p1 = new Point(10, 20);
            Point p2 = p1;

            p2.X = 99;

            Console.WriteLine($"p1.X: {p1.X}");
            Console.WriteLine($"p2.X: {p2.X}");

            // 2. REFERENCE TYPE
            Console.WriteLine("\n=== REFERENCE TYPE ===");

            Person person1 = new Person("Alice");
            Person person2 = person1;

            person2.Name = "David";

            Console.WriteLine($"person1.Name: {person1.Name}");
            Console.WriteLine($"person2.Name: {person2.Name}");

            // 3. METHOD PARAMETERS
            Console.WriteLine("\n=== METHOD PARAMETERS ===");

            int number = 10;
            ChangeValue(number);

            Console.WriteLine($"Number: {number}");

            ChangeReference(person1);

            Console.WriteLine($"After modification: {person1.Name}");

            ReplaceReference(person1);

            Console.WriteLine($"After replacement: {person1.Name}");

            // 4. GARBAGE COLLECTOR
            Console.WriteLine("\n=== GARBAGE COLLECTOR ===");

            Console.WriteLine(
                $"Gen 0 collections: {GC.CollectionCount(0)}"
            );

            Console.WriteLine(
                $"Gen 1 collections: {GC.CollectionCount(1)}"
            );

            Console.WriteLine(
                $"Gen 2 collections: {GC.CollectionCount(2)}"
            );

            // 5. GC GENERATION
            Console.WriteLine("\n=== OBJECT GENERATION ===");

            Person student = new Person("Emma");

            Console.WriteLine(
                $"Student generation: {GC.GetGeneration(student)}"
            );

            Console.WriteLine("\nProgram completed.");
        }
    }
}
