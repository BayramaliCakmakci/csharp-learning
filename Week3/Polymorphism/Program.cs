
using System;

namespace Polymorphism
{
    class Payment
    {
        public virtual void ProcessPayment()
        {
            Console.WriteLine("Processing payment...");
        }
    }

    class CreditCardPayment : Payment
    {
        public override void ProcessPayment()
        {
            Console.WriteLine("Processing credit card payment...");
        }
    }

    class CashPayment : Payment
    {
        public override void ProcessPayment()
        {
            Console.WriteLine("Processing cash payment...");

        }
    }

    class PaymentService
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Payment: {amount}");
        }

        public void Pay(decimal amount, string currency)
        {
            Console.WriteLine($"Payment: {amount} {currency}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Payment payment1 = new CreditCardPayment();
            Payment payment2 = new CashPayment();

            payment1.ProcessPayment();
            payment2.ProcessPayment();

            PaymentService service = new PaymentService();
            service.Pay(100m);
            service.Pay(200m, "USD");
        }
    }
}

