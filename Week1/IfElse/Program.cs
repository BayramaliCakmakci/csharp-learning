using System;

namespace IfElse
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age:");
            if (int.TryParse(Console.ReadLine(),out int age))
            {
                if (age >= 18)
                {
                    Console.WriteLine("You are an adult. ");

                }
                else if (age >= 13 && age < 18)
                {
                    Console.WriteLine("You are a teenager. ");
                }
                else if (age >= 0 && age <= 12)
                {
                Console.WriteLine("You are a child. ");
                }
                else if (age<0)
                {
                Console.WriteLine("Invalid age.");
                }

            }
            else
            {
                Console.WriteLine("Invalid Integer Input. ");
            }
        }
    }
}
