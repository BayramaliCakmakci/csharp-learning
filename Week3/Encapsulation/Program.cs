
using System;

namespace Encapsulation
{
    class BankAccount
    {
        private decimal _balance;

        public decimal Balance
        {
            get { return _balance; }
        }

        public BankAccount(decimal initialBalance)
        {
            if(initialBalance < 0)
            {
                throw new ArgumentException("Balance cannot be positive.");
            }
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentException("Amount must be positive.");
            }
            _balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            
            if(amount <= 0 || amount > _balance)
            {
                return false;
            }

            _balance -= amount;
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
    BankAccount account = new BankAccount(1000m);

    account.Deposit(500m);
    Console.WriteLine($"After deposit: {account.Balance}");

    bool success = account.Withdraw(300m);
    Console.WriteLine($"Withdrawal successful: {success}");
    Console.WriteLine($"Final balance: {account.Balance}");

    bool failed = account.Withdraw(2000m);
    Console.WriteLine($"Invalid withdrawal: {failed}");
    Console.WriteLine($"Balance unchanged: {account.Balance}");

        }
    }
}