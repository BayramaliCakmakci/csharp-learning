/*
using System;

namespace MethodsAndProp{

    class Calculator{

         public int Add(int a, int b){

            return a+b;
        }

        public double Add(double a, double b){
            return a+b;
        }

        public int Add(int a, int b , int c=1){

            return a+b+c;
        }


    }

    class Program{
        static void Main(string[] args){

            Calculator calc1 = new Calculator();

            Console.WriteLine(calc1.Add(5,6)) ;
            Console.WriteLine(calc1.Add(4.7,8.2));
            Console.WriteLine(calc1.Add(7,5,2));
        }
    }
}
*/

using System.Linq.Expressions;

namespace MethodsAndProp{
    

    class Product
    {
        
        public string name{get;set;} = "";

        private int _price;
        public int Price{

            get
            {
                return _price;
            }

            set
            {
                if (value >= 0)
                {
                    _price = value;
                }
                else{
                throw new ArgumentException("Price can not be negative.");
            
                }
            }
            
        }

    } 

    class Program
    {
        
        static void Main(string[] args)
        {
            
            Product product = new Product();

            product.name = "Laptop";
            product.Price = 25000;

            Console.WriteLine(product.Price);

            product.Price = -500;

            Console.WriteLine(product.Price);
            
                        try
            {
                product.Price = -500;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

}