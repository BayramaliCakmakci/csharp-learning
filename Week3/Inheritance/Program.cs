
using System;

namespace Inheritance
{
    class Employee
    {
        public string Name;
        protected decimal Salary;

        public Employee(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Salary: {Salary}");
        }
    }

    class Developer : Employee
    {
        public string ProgrammingLanguage;

        public Developer(string name, decimal salary,string programmingLanguage): base(name, salary)
        {
            ProgrammingLanguage = programmingLanguage;

        }

        public void WriteCode()
        {
            Console.WriteLine(
                $"{Name} is coding in {ProgrammingLanguage}.");
        }
    }

    class Manager : Employee
    {
        public decimal Bonus;

        public Manager(string name, decimal salary,decimal bonus): base(name, salary)
        {
           Bonus = bonus;
        }
        public override void DisplayInfo()
{
    base.DisplayInfo();
    Console.WriteLine($"Bonus: {Bonus}");
}

        public decimal CalculateTotalSalary()
        {
            return Salary + Bonus;            
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Developer developer =
                new Developer("Alex", 50000m, "C#");

            Manager manager =
                new Manager("Emma", 70000m, 10000m);

            developer.DisplayInfo();
            developer.WriteCode();

            Console.WriteLine();

            manager.DisplayInfo();
            Console.WriteLine(
                $"Total Salary: {manager.CalculateTotalSalary()}");
        }
    }
}
