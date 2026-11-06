/*

using System;

namespace AccessModifiers
{
    class BankAccount
    {
        public string OwnerName;
        private decimal _balance;
        public void Deposit(decimal amount)
        {
            _balance += amount;


        }
        public void ShowBalance()
        {
            Console.WriteLine($"Your Balance is : {_balance}");

        }
    }            
    class Program
    {   
        static void Main(string[] args)
        {
            BankAccount b1= new BankAccount();
            b1.OwnerName = "Jack Stimpson";
            b1.Deposit(100000);
            b1.ShowBalance();


        }
    }

} */


using System;

namespace AccessModifiers
{
    class GameCharacter
    {
        public string Name;
        private int _health;

        public void SetHealth(int value)
        {
            _health = value;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                Console.WriteLine("Damage cannot be negative.");
            }
            else if (damage >= _health)
            {
                _health = 0;
            }
            else
            {
                _health -= damage;
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine($"{Name} - Health: {_health}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            GameCharacter g1 = new GameCharacter();

            g1.Name = "Warrior";
            g1.SetHealth(100);

            g1.TakeDamage(30);
            g1.ShowStatus();

            g1.TakeDamage(100);
            g1.ShowStatus();
        }
    }
}