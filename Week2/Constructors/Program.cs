using System;

namespace Constructurs
{
    
    class Car
    {
        public string Brand;
        public string Model;

        public Car()
        {
         Brand = "Unknown";
         Model = "Unknown";

        }

        public Car(string brand,string model)
        {
            Brand = brand;
            Model = model;
        }

    public void DisplayInfos()
        {
            Console.WriteLine($"Brand : {Brand}");
            Console.WriteLine($"Model : {Model}");

        }


    }

    class Program
    {
        
        static void Main(string[] args)
        {
                Car car1 = new Car();
                Car car2 = new Car("BMW","M3");

            car1.DisplayInfos();
            car2.DisplayInfos();


        }
    }


}