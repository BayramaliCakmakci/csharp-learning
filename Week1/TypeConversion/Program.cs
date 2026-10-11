using System;

namespace TypeCon
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");

            if (int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine($"You entered: {number}");
                Console.WriteLine($"Double: {number * 2}");
            }

            else
            {
                Console.WriteLine("Invalid integer input.");
            }
        }
    }
}
