using System;


namespace Switch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a day number: ");

            if(int.TryParse(Console.ReadLine(), out int day))
            {
                switch (day)
                {
                    case 1:
                    Console.WriteLine("Monday");
                    break;

                    case 2:
                    Console.WriteLine("Tuesday");
                    break;

                    case 3:
                    Console.WriteLine("Wednesday");
                    break;

                    case 4:
                    Console.WriteLine("Thursday");
                    break;

                    case 5:
                    Console.WriteLine("Friday");
                    break;

                    case 6:
                    Console.WriteLine("Saturday");
                    break;

                    case 7:
                    Console.WriteLine("Sunday");
                    break;

                    default:
                    Console.WriteLine("Invalid day number. ");
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid integer input. ");
            }

        }
    }
}