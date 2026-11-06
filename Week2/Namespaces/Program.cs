
using System;
using Vehicles;
using VehicleCar = Vehicles.Car;
using ElectronicCar = Electronics.Car;

namespace Vehicles
{
    public class Car
    {
        public string Brand;

        public Car(string brand)
        {
            Brand = brand;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Vehicle Brand: {Brand}");
        }
    }
}

namespace Electronics
{
    public class Car
    {
        public string Brand;

        public Car(string brand)
        {
            Brand = brand;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Electronic Brand: {Brand}");
        }
    }
}

namespace Application
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Fully Qualified Name
            Vehicles.Car car1 = new Vehicles.Car("BMW");
            car1.PrintInfo();

            // 2. Using Directive
            // Only Vehicles is imported as a regular namespace.
            Car car2 = new Car("Toyota");
            car2.PrintInfo();

            // 3. Namespace Alias
            VehicleCar car3 = new VehicleCar("Mercedes");
            car3.PrintInfo();

            ElectronicCar car4 = new ElectronicCar("Samsung");
            car4.DisplayInfo();

            // 4. Name Conflict
            // Importing both namespaces with regular using
            // directives would make the unqualified Car ambiguous.
            // Aliases and fully qualified names avoid this issue.
        }
    }
}
