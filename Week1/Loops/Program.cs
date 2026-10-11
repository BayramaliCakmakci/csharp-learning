using System;

namespace Loops
{
    class Program
    {
        static void Main(string[] args)
        {
            string choice;

            do{
                int number;
            Console.Write("Enter a positice integer: ");

            while(!int.TryParse(Console.ReadLine(), out int number) || number <=0 )
            {
                Console.WriteLine("Invalid input. Try again.");
                
            }

           
            
               for(int i = 1; i <= number; i++)
            {
                Console.WriteLine($"{i}");
            } 

            Console.WriteLine("Do you want to run again? (y/n): ");
            choice = Console.ReadLine();

            while(!string.TryParse(Console.ReadLine(),out string choice))
                {
                    Console.WriteLine("Invalid input. Try again.");
                }
            }while(choice == "y");

            Console.WriteLine("Goodbye");
            
        }
    }
}
