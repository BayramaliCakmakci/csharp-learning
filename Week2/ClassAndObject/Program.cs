using System;
using System.IO.Compression;

namespace ClassAndObj
{
    class Student
    {
        public string name;
        public int number;
        public string DepName;


    }
    class Program
    {
        static void Main(string[] args)
        {
            
        Student    st1 = new Student();
        Student     st2 = new Student();

        st1.name = "Dilara";
        st1.number = 111;
        st1.DepName = "Environment Engineering";

        st2.name = "Aylin";
        st2.number = 222;
        st2.DepName = "Chemistery Engineering";

        Console.WriteLine($"Student 1 Name : {st1.name} ");
        Console.WriteLine($"Student 1 Number : {st1.number}");
        Console.WriteLine($"Student 1 Deparment Name : {st1.DepName}");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Student 2 Name : {st2.name} ");
        Console.WriteLine($"Student 2 Number : {st2.number}");
        Console.WriteLine($"Student 2 Deparment Name : {st2.DepName}");

        
    
        }
    }
}